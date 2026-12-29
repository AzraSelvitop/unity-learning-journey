# Test Cases

| ID | Title | Precondition | Steps | Expected Result | Status |
|---|---|---|---|---|---|
| TC-001 | Player info log on start | HelloWorld is attached to Main Camera; Inspector values are default | 1. Open the Console window<br>2. Press Play | "Azra has 100 health." appears once with no errors | Pass |
|---|---|---|---|---|---|
| TC-002 | Inspector value overrides script default | HelloWorld is attached to Main Camera; script default health is 100 | 1. Set Health to 50 in the Inspector<br>2. Press Play | Console shows "Azra has 50 health." | Pass |