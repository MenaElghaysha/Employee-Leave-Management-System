Question 1 – Department relationship

Your requirements say administrators can assign departments, but they don't explicitly say that every employee must have one.
1. Can an employee exist without a department?
No. Every employee must belong to a department.  this is the answer
Yes. Department assignment is optional.

2. How should User and Employee be connected?
Every employee has a User account. Administrators can also have standalone User accounts.
Every User must be associated with an Employee, including administrators.  this is the answer

3. Can an employee have no manager?
Yes. Top-level managers or administrators may have no manager.
No. Every employee must have a manager.

4. Which days are weekends?
Friday and Saturday (Egypt).
Saturday and Sunday.
Make weekends configurable.

5. How should leave balances work?
One balance per employee, leave type and leave year.
One balance per employee and leave type, without a yearly period.

Submit design decisions
5. A few requirements that must influence our implementation
I don't want us to overlook these:
Requirement	Design consequence
Soft delete	Employee has IsActive
Manager assignment	Employee has a self-referencing manager relationship
Refresh tokens	We need persistent refresh-token management
Leave rejection reason	LeaveRequest needs a rejection reason
Approval history	Store approver and timestamps
Leave balance	Track allocated, used, pending days
Concurrency	Protect balance updates and conflicting approvals
Audit history	Preserve actor, action, entity and timestamp
Also, the original requirement says delete employees, but the extended requirement explicitly says soft deletion. We'll follow the extended requirement: deactivate employees, never physically delete historical records.