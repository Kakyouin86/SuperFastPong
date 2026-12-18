# SUPER FAST Pong: changelog 2026-12-18c, audit_animators reads old controllers (#TOOLS-ANIM1)

### Summary
```
Tools/audit_animators.py no longer stops on a transition that points at a state in another file (#TOOLS-ANIM1)
```

### Description
```
Old third-party controllers write a transition's destination as {fileID: N, guid: ...} (a state in another file). The audit only accepted {fileID: N} and stopped with an error on the first one. It now reads the fileID either way. Same file in every project (Tools/). No game file changed.
```

- **Checked:** run on a project that has such a controller: the report comes out whole and lists those two transitions under "transition -> MISSING state".
- **To undo:** put back the two "m_DstState" / "m_DstStateMachine" patterns ending in \}.
