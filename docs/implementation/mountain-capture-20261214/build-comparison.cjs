// Run with Node and sharp from the Windward repository root.
const fs = require('node:fs');
const sharp = require('sharp');
const studio = 'docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio';
const source = 'docs/implementation/mountain-capture-20261214';
const baseline = JSON.parse(fs.readFileSync(studio + '/data/unity-baseline.json'));
const lines = fs.readFileSync(source + '/source.tsv','utf8').split(/\r?\n/);
const rooms = lines.filter(line => line.startsWith('ROOM\t'));
async function picture(file) {
  const dest='comparison-images/'+file.slice(source.length+1).replace('/','-').replace('.png','.webp');
  await sharp(file).resize({width:1200,withoutEnlargement:true}).webp({lossless:true}).toFile(studio+'/'+dest);
  return dest;
}
async function build() {
  fs.mkdirSync(studio+'/comparison-images',{recursive:true});
  const list = [];
  for (const line of rooms) {
    const [,key,,...coords] = line.split('\t');
    const [number,name] = key.split('_');
    const room = baseline.unityGraphs.rooms.find(r => r.name === name);
    if (!room || !baseline.rooms[room.id]) throw new Error(name);
    list.push({
      name, number, chapter:room.id.split('-')[1],
      frames:[coords.slice(0,4).map(Number),room.frame],
      photos:[await picture(source+'/'+key+'.png'),await picture(source+'/adjusted/'+name+'.png')],
      camera:await picture(source+'/native/'+key+'.png')
    });
  }
  if (list.length !== 32) throw new Error('Expected 32 room pairs');
  fs.writeFileSync(studio+'/comparison-data.js','window.roomComparison = '+JSON.stringify(list,null,2)+';\n');
}
build().catch(error=>{console.error(error);process.exitCode=1});