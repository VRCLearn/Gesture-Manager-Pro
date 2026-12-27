import { existsSync, readFileSync, watch, writeFileSync } from 'node:fs';
import { initWasm, Resvg } from '@resvg/resvg-wasm';

const assets = new URL('../docs/assets/', import.meta.url);
const source = new URL('icon.svg', assets);
const target = new URL('../Packages/com.vrclearn.gesture-manager-pro/Scripts/Editor/GestureManagerProIcon.png', import.meta.url);
await initWasm(readFileSync(new URL(import.meta.resolve('@resvg/resvg-wasm/index_bg.wasm'))));

function render() {
    const svg = new Resvg(readFileSync(source));
    try {
        const image = svg.render();
        try {
            if (image.width !== 256 || image.height !== 256) {
                throw new Error('Expected a 256 × 256 icon.');
            }
            return Buffer.from(image.asPng());
        } finally {
            image.free();
        }
    } finally {
        svg.free();
    }
}

function build() {
    const png = render();
    if (existsSync(target) && png.equals(readFileSync(target))) return;
    if (process.argv.includes('--check')) {
        throw new Error('Unity icon missing or stale. Run npm run build in Artwork.');
    }
    writeFileSync(target, png);
    console.log('Exported GestureManagerProIcon.png');
}

if (process.argv.includes('--watch')) {
    let timer;
    watch(assets, (_, file) => {
        if (file && file !== 'icon.svg') return;
        clearTimeout(timer);
        timer = setTimeout(() => {
            try {
                build();
            } catch (error) {
                console.error(error);
            }
        }, 120);
    });
}
build();
