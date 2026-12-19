const path = require('node:path');
const r = require('@pixi-spine/runtime-3.8');
const { loadActor, fs } = require('./actor.cjs');
process.chdir(path.resolve(__dirname, '../..'));
const out = 'src/Morpheus/spine';
const controls = new WeakMap();

// 3.8 的读取器会把贝塞尔控制点离散化，转换前保留二进制中记录的原值。
class Reader extends r.SkeletonBinary {
  setCurve(timeline, index, ...values) {
    if (!controls.has(timeline)) controls.set(timeline, []);
    controls.get(timeline)[index] = values;
    super.setCurve(timeline, index, ...values);
  }
}

function vertices(mesh) {
  if (!mesh.bones) return Array.from(mesh.vertices);
  const data = [];
  let v = 0;
  for (let k = 0; k < mesh.bones.length;) {
    const count = mesh.bones[k++];
    data.push(count);
    for (let i = 0; i < count; i++)
      data.push(mesh.bones[k++], mesh.vertices[v++], mesh.vertices[v++], mesh.vertices[v++]);
  }
  return data;
}

function skin(d) {
  const attachments = {};
  d.defaultSkin.attachments.forEach((slot, index) => {
    const group = attachments[d.slots[index].name] = {};
    for (const [name, m] of Object.entries(slot)) {
      if (m instanceof r.ClippingAttachment)
        group[name] = {type:'clipping', end:m.endSlot.name, vertexCount:m.worldVerticesLength/2, vertices:vertices(m)};
      else if (m instanceof r.MeshAttachment)
        group[name] = {type:'mesh', path:m.path, uvs:Array.from(m.regionUVs), triangles:Array.from(m.triangles),
          hull:m.hullLength/2, vertices:vertices(m)};
      else throw Error('不支持的附件：' + name);
    }
  });
  return {name:'default', attachments};
}

// 4.2 为每个通道保存绝对时间和值，形变时间轴的值域固定为 0 到 1。
function keys(t, stride, values, deformCurve = false) {
  const frames = Array.from({length:t.frames.length / stride}, (_, i) => ({
    time:t.frames[i * stride], data:values(i * stride, i),
  }));
  return frames.map(({time, data}, i) => {
    const next = frames[i+1];
    const p = controls.get(t)?.[i];
    const frame = {time};
    if (p && next) {
      const x = u => time + (next.time - time) * u;
      frame.curve = data.flatMap((start, j) => {
        const end = deformCurve ? 1 : next.data[j];
        const y = v => start + (end - start) * v;
        return [x(p[0]), y(p[1]), x(p[2]), y(p[3])];
      });
    } else if (next && t.getCurveType(i) === 1) frame.curve='stepped';
    return frame;
  });
}

function boneFrames(t, name) {
  const stride = name === 'rotate' ? 2 : 3;
  let previous;
  const samples = [];
  const list = keys(t, stride, start => {
    const values = Array.from(t.frames.slice(start+1, start+stride));
    if (stride === 2) {
      if (previous !== undefined) values[0] += 360 * Math.round((previous - values[0])/360);
      previous = values[0];
    }
    samples.push(values);
    return values;
  });
  if (samples.every(row => row.every(v => v === (name === 'scale' ? 1 : 0)))) return;
  return list.map((frame,i) => stride === 2 ? {...frame, value:samples[i][0]}
    : {...frame, x:samples[i][0], y:samples[i][1]});
}

function deform(t) {
  const mesh = t.attachment;
  const data = t.frameVertices.map(row => Array.from(row, (v,i) => v - (mesh.bones ? 0 : mesh.vertices[i])));
  if (data.every(row => row.every(v => !v))) return;
  return keys(t, 1, () => [0], true).map((frame,i) => {
    const row = data[i];
    const first = row.findIndex(v => v !== 0);
    if (first < 0) return frame;
    return {...frame, offset:first, vertices:row.slice(first, row.findLastIndex(v => v !== 0)+1)};
  });
}

const hex = channels => channels.map(v => Math.round(255*v).toString(16).padStart(2,'0')).join('');
function animation(d,a) {
  const bones = {}, slots = {}, meshes = {}, result = {bones, slots, attachments:{default:meshes}};
  for (const t of a.timelines) {
    const slot = d.slots[t.slotIndex];
    const bone = d.bones[t.boneIndex];
    if (bone) {
      const name = t instanceof r.RotateTimeline ? 'rotate' : t instanceof r.ScaleTimeline ? 'scale'
        : t instanceof r.ShearTimeline ? 'shear' : 'translate';
      const frames = boneFrames(t,name);
      if (frames) (bones[bone.name] ??= {})[name] = frames;
    } else if (t instanceof r.DeformTimeline) {
      const frames = deform(t);
      if (frames) (meshes[slot.name] ??= {})[t.attachment.name] = {deform:frames};
    } else if (t instanceof r.AttachmentTimeline) {
      if (t.attachmentNames.every(value => value === slot.attachmentName)) continue;
      (slots[slot.name] ??= {}).attachment = t.attachmentNames.map((name,i)=>({time:t.frames[i], name}));
    } else if (t instanceof r.ColorTimeline) {
      const samples = [];
      const frames = keys(t, 5, start => {
        const values = Array.from(t.frames.slice(start+1,start+5));
        samples.push(hex(values));
        return values;
      });
      if (samples.every(v => v === 'ffffffff')) continue;
      (slots[slot.name] ??= {}).rgba = frames.map((f,i) => ({...f, color:samples[i]}));
    } else if (t instanceof r.DrawOrderTimeline) {
      result.drawOrder = t.drawOrders.map((row,i) => {
        const offsets = [];
        row?.forEach((index, pos) => {
          if (index !== pos) offsets.push({slot:d.slots[index].name,offset:pos-index,index});
        });
        offsets.sort((a,b)=>a.index-b.index);
        return {time:t.frames[i], offsets:offsets.map(({slot,offset})=>({slot,offset}))};
      });
    } else if (t instanceof r.EventTimeline) {
      result.events = t.events.map(e => ({time:e.time, name:e.data.name}));
    } else if (t instanceof r.IkConstraintTimeline || t instanceof r.TransformConstraintTimeline) {
      // 当前骨骼的约束时间轴均只有初始姿势。
      if (t.getFrameCount() !== 1) throw Error('约束动画缺失：' + a.name);
    } else throw Error('不支持的时间轴：' + t.constructor.name);
  }
  return result;
}

function exportSkeleton(kind, clips) {
  const {data:d, id, atlasText, pagePath} = loadActor(kind, Reader);
  const constraint = x => ({name:x.name, order:x.order, bones:x.bones.map(b=>b.name), target:x.target.name});
  const animations = {};
  for(const [action, names] of Object.entries(clips)){
    const timeline = animation(d,d.findAnimation(action));
    for (const name of names) animations[name] = timeline;
  }
  const model = {
    skeleton:{spine:'4.2.43'},
    bones:d.bones.map(b => ({name:b.name, parent:b.parent?.name, length:b.length, x:b.x,y:b.y,
      rotation:b.rotation, scaleX:b.scaleX, scaleY:b.scaleY, shearX:b.shearX, shearY:b.shearY,
      inherit:['normal','onlyTranslation','noRotationOrReflection','noScale','noScaleOrReflection'][b.transformMode]})),
    slots:d.slots.map(s=>({name:s.name, bone:s.boneData.name, attachment:s.attachmentName ?? undefined})),
    ik:d.ikConstraints.map(x=>({...constraint(x),mix:x.mix,bendPositive:x.bendDirection>0,softness:x.softness})),
    transform:d.transformConstraints.map(x=>({...constraint(x),mixRotate:x.rotateMix,mixX:x.translateMix,
      mixY:x.translateMix,mixScaleX:x.scaleMix,mixScaleY:x.scaleMix,mixShearY:x.shearMix})),
    skins:[skin(d)], events:Object.fromEntries(d.events.map(e=>[e.name,{}])), animations,
  };
  const base = out + '/' + kind;
  fs.writeFileSync(base+'.atlas',atlasText.replace(id+'.png',kind+'.png'));
  fs.copyFileSync(pagePath,base+'.png');
  fs.writeFileSync(base+'.spine-json',JSON.stringify(model, (_,v) => typeof v === 'number' ? +v.toFixed(7) : v));
  console.log(kind, d.bones.length, 'bones', Object.keys(animations));
}

fs.mkdirSync(out,{recursive:true});
exportSkeleton('battle', {
  Start:['start'], Idle:['idle_loop'], Attack:['attack'], Skill_1:['cast'], Die:['die'],
});
exportSkeleton('base',{
  Relax:['relaxed_loop'], Interact:['interact'], Sit:['overgrowth_loop','hive_loop','glory_loop'],
});
exportSkeleton('kalton', {
  Start:['start'], Idle:['idle_loop'], Attack:['attack'], Die:['die'],
});
