import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { AuditLog } from '../../../models';
import { AuditLogService } from '../../../services';

@Component({
  selector: 'app-audit-logs',
  imports: [CommonModule, FormsModule],
  templateUrl: './audit-logs.html',
  styleUrl: './audit-logs.css'
})
export class AuditLogs implements OnInit {
  auditLogs: AuditLog[] = [];
  selectedTable = 'User';

  constructor(
    private auditLogService: AuditLogService,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    this.loadLogs();
  }

  loadLogs(): void {
    console.log('Loading audit logs for table:', this.selectedTable);
    console.log('Making API call to:', `https://localhost:7164/api/AuditLog/${this.selectedTable}`);
    
    this.auditLogService.getLogs(this.selectedTable).subscribe({
      next: (logs) => {
        console.log('API call successful');
        console.log('Received audit logs:', logs);
        console.log('Logs count:', logs?.length);
        console.log('Response type:', typeof logs);
        this.auditLogs = logs;
      },
      error: (err) => {
        console.error('API call failed');
        console.error('Error loading audit logs:', err);
        console.error('Error status:', err.status);
        console.error('Error message:', err.message);
        this.toastr.error('Failed to load audit logs', 'Error');
      }
    });
  }

  getActionClass(action: string): string {
    const classes: { [key: string]: string } = {
      'INSERT': 'bg-success',
      'UPDATE': 'bg-warning',
      'DELETE': 'bg-danger'
    };
    return classes[action] || 'bg-secondary';
  }

  viewOldValues(oldValues: string | undefined): void {
    if (oldValues) {
      alert(`Old Values:\n\n${oldValues}`);
    }
  }

  viewNewValues(newValues: string | undefined): void {
    if (newValues) {
      alert(`New Values:\n\n${newValues}`);
    }
  }
}
