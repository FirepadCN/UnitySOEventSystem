``` mermaid
flowchart LR
  S[ScoreManager] -- Raise(100) --> E[(ScoreChangedEvent.asset)]
  E -- dispatch --> L1[UI_ScoreView(IntEventListener)]
  E -- dispatch --> L2[任何其他监听者...]
  L1 -->|UnityEvent<int>| UI[更新分数文本]
```
