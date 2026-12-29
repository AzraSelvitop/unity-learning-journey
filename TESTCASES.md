# Test Cases

| ID | Title | Precondition | Steps | Expected Result | Status |
|---|---|---|---|---|---|
| TC-001 | Player info log on start | HelloWorld is attached to Main Camera; Inspector values are default | 1. Open the Console window<br>2. Press Play | "Azra has 100 health." appears once with no errors | Pass |
| TC-002 | Inspector value overrides script default | HelloWorld is attached to Main Camera; script default health is 100 | 1. Set Health to 50 in the Inspector<br>2. Press Play | Console shows "Azra has 50 health." | Pass |
| TC-003 | Health 0 (boundary) | HelloWorld is attached to Main Camera | 1. Set Health to 0<br>2. Press Play | Console shows "Game Over" | Pass |
| TC-004 | Health 29 (boundary) | HelloWorld is attached to Main Camera | 1. Set Health to 29<br>2. Press Play | Console shows "Low health!" | Pass |
| TC-005 | Health 30 (boundary) | HelloWorld is attached to Main Camera | 1. Set Health to 30<br>2. Press Play | Console shows "Player is fine." | Pass |
| TC-006 | Negative health | HelloWorld is attached to Main Camera | 1. Set Health to -5<br>2. Press Play | Console shows "Game Over" | Pass |