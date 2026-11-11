export function cameraRect(room,mode='original'){
 return (mode==='original'?room.originalCameras?.[0]?.rect:mode==='current'?room.currentCameras?.[0]?.rect:null)??{x:0,y:0,w:room.frame[2],h:room.frame[3]};
}
export function sameContentPosition(before,after){return before.length===after.length&&before.every((v,i)=>v.id===after[i].id&&v.x===after[i].x&&v.y===after[i].y)}

export function draftViewport(room){return {x:(room.frame[2]-42)/2,y:room.size[1]===1?0:(room.frame[3]-23.625)/2,w:42,h:23.625}}
