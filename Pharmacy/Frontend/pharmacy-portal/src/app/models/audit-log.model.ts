export interface AuditLog {
  id: number;
  tableName: string;
  action: string;
  oldValues?: string;
  newValues?: string;
  changedBy: string;
  createdDate: Date;
}

export interface AuditLogCreate {
  tableName: string;
  action: string;
  oldValues?: string;
  newValues?: string;
  changedBy: string;
}