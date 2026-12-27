export type Role = 'Employee' | 'Manager' | 'Administrator'
export type LeaveStatus = 'Pending' | 'Approved' | 'Rejected' | 'Cancelled'

export const roles: Role[] = ['Employee', 'Manager', 'Administrator']
export const leaveStatuses: LeaveStatus[] = ['Pending', 'Approved', 'Rejected', 'Cancelled']

export interface Paged<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
}

export interface CurrentUser {
  employeeId: number
  fullName: string
  email: string
  role: Role
}

export interface AuthResponse {
  accessToken: string
  user: CurrentUser
}

export interface EmployeeListItem {
  id: number
  fullName: string
  email: string
  department: string
  jobTitle: string
  hireDate: string
  manager: string | null
  role: Role
  isActive: boolean
}

export interface EmployeeDetails extends EmployeeListItem {
  departmentId: number
  managerId: number | null
}

export interface Manager {
  id: number
  fullName: string
}

export interface Department {
  id: number
  name: string
  employeeCount: number
}

export interface LeaveType {
  id: number
  name: string
  daysPerYear: number
  isActive: boolean
}

export interface LeaveBalance {
  leaveTypeId: number
  leaveType: string
  year: number
  allocated: number
  used: number
  pending: number
  remaining: number
}

export interface LeaveRequest {
  id: number
  employeeId: number
  employee: string
  department: string
  leaveType: string
  startDate: string
  endDate: string
  days: number
  reason: string
  status: LeaveStatus
  rejectionReason: string | null
  decidedBy: string | null
  decidedAt: string | null
  createdAt: string
}

export interface AuditLog {
  id: number
  userName: string
  action: string
  entity: string
  entityId: number
  details: string | null
  date: string
}

export interface Dashboard {
  personal: {
    balances: LeaveBalance[]
    pendingRequests: number
    approvedThisYear: number
    rejectedRequests: number
  }
  team: {
    teamMembers: number
    pendingRequests: number
    approvedThisMonth: number
    employeesCurrentlyAway: number
  } | null
  system: {
    totalEmployees: number
    activeEmployees: number
    departments: number
    pendingLeaveRequests: number
    approvedThisMonth: number
  } | null
}
