using Part_02;

Department dept = new Department { DeptID = 1, DeptName = "IT" };
Club club = new Club { ClubID = 1, ClubName = "Sports Club" };

Employee emp1 = new Employee { EmployeeID = 1, VacationStock = 5 };
dept.AddStaff(emp1);
club.AddMember(emp1);

emp1.BirthDate = new DateTime(1960, 1, 1);

Employee emp2 = new Employee { EmployeeID = 2, VacationStock = 10 };
dept.AddStaff(emp2);
club.AddMember(emp2);

emp2.RequestVacation(DateTime.Now, DateTime.Now.AddDays(15));

SalesPerson sp = new SalesPerson { EmployeeID = 3, AchievedTarget = 50 };
dept.AddStaff(sp);
club.AddMember(sp);

sp.CheckTarget(100);

BoardMember bm = new BoardMember { EmployeeID = 4 };
dept.AddStaff(bm);
club.AddMember(bm);

bm.BirthDate = new DateTime(1950, 1, 1);
bm.Resign();