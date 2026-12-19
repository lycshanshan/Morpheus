const { createCanvas } = require('@napi-rs/canvas');
const fs = require('node:fs');
const path = require('node:path');
const folder = path.resolve(__dirname, '../../src/Morpheus/images');
const tau = Math.PI * 2;
const circle = (c, r, fill, stroke, w = 1) => {
  c.beginPath();
  c.arc(0, 0, r, 0, tau);
  if (fill) {
    c.fillStyle = fill;
    c.fill();
  }
  if (stroke) {
    c.lineWidth = w;
    c.strokeStyle = stroke;
    c.stroke();
  }
};
function star(c, x, y, size, color) {
  c.beginPath();
  for (let i = 0; i < 8; i++) {
    const theta = (i * tau) / 8,
      r = i % 2 ? 0.3 * size : size;
    c.lineTo(x + Math.cos(theta) * r, y + Math.sin(theta) * r * 1.25);
  }
  c.closePath();
  c.fillStyle = color;
  c.fill();
}
function rim(c) {
  const gold = c.createLinearGradient(0, -118, 0, 118);
  for (const [t, col] of [
    [0, '#fff3bf'],
    [0.25, '#bb8553'],
    [0.56, '#f2d995'],
    [0.82, '#986342'],
    [1, '#e2ac6b'],
  ])
    gold.addColorStop(t, col);
  return gold;
}
function glass(c) {
  circle(c, 110, '#07132c', '#111020', 10);
  circle(c, 108, '#113749', rim(c), 6);
  const gradient = c.createRadialGradient(-14, -24, 5, 0, 0, 99);
  gradient.addColorStop(0, '#245569');
  gradient.addColorStop(0.54, '#104356');
  gradient.addColorStop(0.82, '#16676f');
  gradient.addColorStop(1, '#80edcb');
  circle(c, 94, gradient, '#041b34', 5);
}
function thread(c) {
  for (let i = 0; i < 3; i++) {
    c.rotate(tau / 3);
    c.beginPath();
    c.ellipse(3, 0, 97, 74, 0.42, Math.PI * 0.58, Math.PI * 1.23);
    c.strokeStyle = '#a7ffe582';
    c.lineWidth = 2;
    c.stroke();
  }
}
function stars(c) {
  for (let i = 0; i < 12; i++) {
    c.rotate(tau / 12);
    star(c, 0, 83, i % 3 === 0 ? 6 : 3, '#ffefa8');
  }
}
function needles(c) {
  for (let i = 0; i < 4; i++) {
    c.rotate(tau / 4);
    c.beginPath();
    c.moveTo(-14, -103);
    c.lineTo(0, -125);
    c.lineTo(14, -103);
    c.lineTo(0, -88);
    c.closePath();
    c.strokeStyle = '#271f31';
    c.lineWidth = 3;
    c.stroke();
    c.fillStyle = rim(c);
    c.fill();
    c.beginPath();
    c.moveTo(0, -118);
    c.lineTo(6, -103);
    c.lineTo(0, -96);
    c.lineTo(-6, -103);
    c.closePath();
    c.fillStyle = '#186270';
    c.fill();
  }
}
function glow(c) {
  c.lineCap = 'round';
  c.beginPath();
  c.arc(0, 0, 76, 3.77, 4.37);
  c.lineWidth = 6;
  c.strokeStyle = '#ccfff58c';
  c.stroke();
  star(c, -62, -54, 10, '#fff8c5');
  star(c, 58, 52, 8, '#c9ffef');
}
function exportOrb(name, size, layers) {
  const canvas = createCanvas(size, size),
    c = canvas.getContext('2d');
  c.scale(size / 256, size / 256);
  c.translate(128, 128);
  for (const paint of layers) {
    c.save();
    paint(c);
    c.restore();
  }
  fs.writeFileSync(path.join(folder, name + '.png'), canvas.toBuffer('image/png'));
}
const layers = [glass, thread, stars, needles, glow];
layers.forEach((draw, i) => exportOrb('energy_orb_layer_' + (i + 1), 256, [draw]));
exportOrb('energy_big', 256, layers);
exportOrb('energy_text', 32, [glass, needles, glow]);
