namespace Employee_System;

[Flags]
public enum SecurityPrivilege : byte
{
    Guest = 1,
    Developer = 2,
    Secretary = 4,
    DBA = 8
}