const photos = import.meta.glob<string>('./comparison-images/*.webp', {
  eager: true, query: '?url', import: 'default',
});

// The production app serves hashed assets next to its JS chunks on the platform CDN.
export function roomPhoto(path: string): string {
  const url = photos['./' + path];
  if (!url) return '';
  if (!import.meta.env.PROD || url.startsWith('data:')) return url;
  return new URL(url.slice(url.lastIndexOf('/') + 1), import.meta.url).href;
}
