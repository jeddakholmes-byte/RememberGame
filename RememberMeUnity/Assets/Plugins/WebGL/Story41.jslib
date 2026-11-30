mergeInto(LibraryManager.library,{
  RememberHideReviewMap: function(hidden){
    var link=document.querySelector('header nav a[href*="edit=1"]');
    if(link) link.hidden=!!hidden;
  },
  RememberSaveSession: function(filename,json){
    var link=document.createElement('a');
    var url=URL.createObjectURL(new Blob([UTF8ToString(json)],{type:'application/json'}));
    link.href=url;link.download=UTF8ToString(filename);document.body.appendChild(link);link.click();link.remove();
    setTimeout(function(){URL.revokeObjectURL(url);},1000);
  }
});
