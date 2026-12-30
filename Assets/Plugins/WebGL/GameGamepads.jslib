// (2026-12-25 #GAMEPAD1) The gamepads as the browser gives them, in its standard layout.
// (2026-12-30 #REVIEW-PHONE1) A frame that is not allowed to ask for gamepads gives none, and no error goes into the game.
mergeInto(LibraryManager.library, {
  $GameGamepad: function (pad) {
    var all = (function () { try { return (navigator.getGamepads && navigator.getGamepads()) || []; } catch (refused) { return []; } })();
    for (var i = 0; i < all.length; i++)
      if (all[i] && all[i].connected && pad-- === 0) return all[i];
    return null;
  },

  GameGamepadCount: function () {
    var all = (function () { try { return (navigator.getGamepads && navigator.getGamepads()) || []; } catch (refused) { return []; } })(), count = 0;
    for (var i = 0; i < all.length; i++) if (all[i] && all[i].connected) count++;
    return count;
  },
  GameGamepadCount__deps: [],

  // part: 0 = left stick, 1 = cross, 2 = right stick. 1 = up, -1 = down.
  GameGamepadVertical: function (pad, part) {
    var g = GameGamepad(pad);
    if (!g) return 0;
    if (part === 0) return -(g.axes[1] || 0);
    if (g.mapping !== "standard") return 0;
    if (part === 2) return -(g.axes[3] || 0);
    var up = g.buttons[12], down = g.buttons[13];
    return (up && up.pressed ? 1 : 0) - (down && down.pressed ? 1 : 0);
  },
  GameGamepadVertical__deps: ["$GameGamepad"],

  GameGamepadStart: function (pad) {
    var g = GameGamepad(pad), start = g && g.buttons[9];
    return start && start.pressed ? 1 : 0;
  },
  GameGamepadStart__deps: ["$GameGamepad"]
});
