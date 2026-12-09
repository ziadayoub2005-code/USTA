# Import Usta into Jira

1. Create a Scrum (or Kanban) project named **Usta** with key **UST**.
2. Make sure the workflow has the statuses Backlog, To Do, In Progress, Testing/QA, Done.
3. Go to *Settings → System → External system import → CSV* and choose `Jira-Import.csv` (UTF-8).
4. Map: Issue Type, Summary, Description, Priority, Status, Component, Epic Name, Epic Link (to Epic Name), Labels; put *Acceptance Criteria* and *Depends On* in the description or custom fields.
5. Import epics and tasks together, then check the counts against `Jira-Epics.csv`.
