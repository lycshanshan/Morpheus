const { createCanvas, loadImage } = require('@napi-rs/canvas'),
  fs = require('fs');
process.chdir(require('node:path').resolve(__dirname, '../..'));
const out = 'src/Morpheus/images/';
function output(name, w, h, fn) {
  const canvas = createCanvas(w, h),
    c = canvas.getContext('2d');
  c.imageSmoothingEnabled = true;
  c.imageSmoothingQuality = 'high';
  fn(c, w, h);
  fs.writeFileSync(out + name + '.png', canvas.toBuffer('image/png'));
}
function back(c, w, h, a, b) {
  let g = c.createRadialGradient(w * 0.5, h * 0.4, 10, w * 0.5, h * 0.45, w * 0.65);
  g.addColorStop(0, a);
  g.addColorStop(1, b);
  c.fillStyle = g;
  c.fillRect(0, 0, w, h);
}
function star(c, x, y, r) {
  c.beginPath();
  for (let i = 0; i < 8; i++) {
    let a = (i * Math.PI) / 4,
      l = r * (i % 2 ? 0.25 : 1);
    c.lineTo(x + Math.cos(a) * l, y + Math.sin(a) * l * 1.24);
  }
  c.closePath();
  c.fill();
}
(async () => {
  fs.copyFileSync('res/Morpheus/Sprite/char_4152_morphs_2.png', out + 'dream.png');
  const portrait = await loadImage('res/Morpheus/Sprite/char_4152_morphs_1.png');
  // 选人、头像与地图各自保留适合界面遮罩的裁剪范围。
  for (let [name, w, h] of [
    ['avatar', 88, 88],
    ['select', 132, 195],
    ['outline', 88, 88],
    ['map', 56, 56],
  ]) {
    output(name, w, h, (c, w, h) => {
      if (name === 'select') {
        back(c, w, h, '#40787f', '#101a33');
        c.fillStyle = '#ffd287';
        star(c, 15, 28, 5);
        star(c, 115, 52, 3);
        c.drawImage(portrait, 341, 0, 287, 424, 0, 0, w, h);
        return;
      }
      c.beginPath();
      c.arc(w / 2, h / 2, w * 0.48, 0, Math.PI * 2);
      c.fillStyle = name === 'outline' ? '#1a1523' : '#efd29c';
      c.fill();
      if (name === 'outline') return;
      c.beginPath();
      c.arc(w / 2, h / 2, w * 0.446, 0, Math.PI * 2);
      c.clip();
      back(c, w, h, '#418989', '#10223d');
      c.drawImage(portrait, 356, 7, 255, 255, 0, 0, w, h);
    });
  }
})();
