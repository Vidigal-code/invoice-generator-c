import { Component } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { AdminAuditLogsComponent } from './audit-logs/admin-audit-logs.component';
import { AdminContractsComponent } from './contracts/admin-contracts.component';
import { AdminUsersComponent } from './users/admin-users.component';

@Component({
  selector: 'app-admin',
  imports: [MatIconModule, MatTabsModule, AdminContractsComponent, AdminUsersComponent, AdminAuditLogsComponent],
  templateUrl: './admin.component.html',
  styleUrl: './admin.component.scss'
})
export class AdminComponent {}
