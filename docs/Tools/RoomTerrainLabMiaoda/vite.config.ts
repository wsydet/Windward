import path from 'path';
import fs from 'node:fs';
import { gzipSync } from 'node:zlib';
import { createHash } from 'node:crypto';
import { defineConfig } from '@lark-apaas/coding-preset-vite-react';

// Package immutable editor JSON losslessly instead of inlining it into executable JS.
// Runs for every dev/build config load so the package always follows the source data.
const studio: string = path.resolve(__dirname, 'client/src/pages/terrain-studio');
const jsonFiles: Record<string, string> = Object.fromEntries(
  fs.readdirSync(path.join(studio, 'data')).filter((name: string): boolean => name.endsWith('.json')).sort()
    .map((name: string): [string, string] => [name, fs.readFileSync(path.join(studio, 'data', name), 'utf8')]),
);
const dataBytes: Buffer = Buffer.from(JSON.stringify(jsonFiles));
const packedBytes: Buffer = gzipSync(dataBytes, { level: 9 });
fs.mkdirSync(path.join(studio, 'generated'), { recursive: true });
fs.writeFileSync(path.join(studio, 'generated/terrain-data.bin'), packedBytes);
fs.writeFileSync(path.join(studio, 'generated/integrity.json'), JSON.stringify({
  sha256: createHash('sha256').update(packedBytes).digest('hex'), files: Object.keys(jsonFiles).length,
}));

export default defineConfig({
  resolve: {
    alias: {
      '@': path.resolve(__dirname, 'client/src'),
    },
  },
});
