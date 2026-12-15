// Unity 6000.7 Web. The engine can suspend inside a touch callback.
// Register those entries with Emscripten's existing JSPI wrapper before
// the first tap. Leave mouse, keyboard and non-JSPI players alone.
mergeInto(LibraryManager.library, {
  CampusTouch__deps: ['$JSEvents'],
  CampusTouch: function() {
    if (!WebAssembly['promising'] || WebAssembly['JSPI_emulated'] ||
        typeof Asyncify === 'undefined' || !Asyncify.asyncExports ||
        typeof wasmTable === 'undefined') return;
    for (var i = 0; i < JSEvents.eventHandlers.length; i++) {
      var handler = JSEvents.eventHandlers[i];
      if (/^touch(start|end|move|cancel)$/.test(handler.eventTypeString) && handler.callbackfunc) {
        Asyncify.asyncExports.add(wasmTable.get(handler.callbackfunc));
      }
    }
  }
});
