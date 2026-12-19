const fs = require('fs');
const { PNG } = require('pngjs');
const r = require('@pixi-spine/runtime-3.8');
const b = require('@pixi-spine/base');
const { BaseTexture } = require('@pixi/core');
function loadActor(name, Reader = r.SkeletonBinary) {
  const k = name === 'kalton',
    base = name === 'base',
    folder = 'res/' + (k ? 'Kalton' : 'Morpheus_new');
  const id = k ? 'token_10073_morphs_ghost' : (base ? 'build_' : '') + 'char_4152_morphs';
  const prefix = folder + '/TextAsset/' + id;
  const suffix = k ? '' : ' (1)';
  const pagePath = folder + '/Texture2D/' + id + suffix + '.png';
  const page = PNG.sync.read(fs.readFileSync(pagePath));
  const atlasText = fs.readFileSync(prefix + '.atlas' + (name === 'battle' ? ' (2)' : suffix) + '.prefab', 'utf8');
  const atlas = new b.TextureAtlas(
    atlasText,
    (_, cb) => cb(BaseTexture.fromBuffer(new Uint8Array(page.data), page.width, page.height)),
  );
  const binary = new Reader(new r.AtlasAttachmentLoader(atlas));
  const data = binary.readSkeletonData(
    new Uint8Array(fs.readFileSync(prefix + '.skel' + suffix + '.prefab')),
  );
  // 卡尔顿动作以全透明常量覆盖默认皮肤，保留动画的形变和贴片切换。
  if (k)
    for (const anim of data.animations) {
      anim.timelines = anim.timelines.filter(
        (t) => !(t instanceof r.ColorTimeline && t.frames.length === 5 && t.frames[4] === 0),
      );
    }
  return { data, id, atlasText, pagePath };
}
module.exports = { loadActor, fs };
