import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'copyStatusBadge',
  standalone: true
})
export class CopyStatusBadgePipe implements PipeTransform {
  transform(status: string | null | undefined): { label: string; cssClass: string } {
    switch (status?.toUpperCase()) {
      case 'AVAILABLE':
        return { label: 'Available', cssClass: 'badge-success' };
      case 'LOANED':
      case 'ISSUED':
        return { label: 'On Loan', cssClass: 'badge-warning' };
      case 'RESERVED':
        return { label: 'Reserved', cssClass: 'badge-info' };
      case 'LOST':
      case 'DAMAGED':
        return { label: status, cssClass: 'badge-danger' };
      default:
        return { label: status || 'Unknown', cssClass: 'badge-neutral' };
    }
  }
}
