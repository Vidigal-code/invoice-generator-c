import { DatePipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { AUDIT_ACTION_LABELS, AUDIT_ENTITY_LABELS } from '../../../core/constants/labels.constants';
import { AuditLog } from '../../../core/models/admin.model';

@Component({
  selector: 'app-audit-log-table',
  imports: [DatePipe],
  templateUrl: './audit-log-table.component.html'
})
export class AuditLogTableComponent {
  readonly logs = input.required<AuditLog[]>();

  readonly actionLabels = AUDIT_ACTION_LABELS;
  readonly entityLabels = AUDIT_ENTITY_LABELS;
}
