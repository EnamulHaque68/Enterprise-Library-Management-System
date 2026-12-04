import { Pipe, PipeTransform } from '@angular/core';

/**
 * Formats monetary values consistently across all LMS portals using the configured currency.
 * Defaults to Bangladeshi Taka (BDT / ৳) unless overridden by institutional settings.
 */
@Pipe({
  name: 'lmsCurrency',
  standalone: true
})
export class LmsCurrencyPipe implements PipeTransform {
  transform(value: number | null | undefined, currencyCode?: string): string {
    const amount = typeof value === 'number' && !isNaN(value) ? value : 0;
    const configuredCode = currencyCode || localStorage.getItem('lms_currency') || 'BDT';

    try {
      return new Intl.NumberFormat('en-BD', {
        style: 'currency',
        currency: configuredCode,
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
      }).format(amount);
    } catch {
      return `৳${amount.toFixed(2)}`;
    }
  }
}
