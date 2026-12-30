import { Pipe, PipeTransform } from '@angular/core';

export type DateFormatMode = 'date' | 'time' | 'short' | 'full';

@Pipe({
  name: 'dateFormat',
  standalone: true,
})
export class DateFormatPipe implements PipeTransform {
  transform(
    value: string | Date | number | null | undefined,
    mode: DateFormatMode = 'short'
  ): string {
    if (!value) return '—';

    const date = value instanceof Date ? value : new Date(value);
    if (Number.isNaN(date.getTime())) return '—';

    const options: Intl.DateTimeFormatOptions = (() => {
      switch (mode) {
        case 'date':
          return { year: 'numeric', month: 'short', day: '2-digit' };
        case 'time':
          return { hour: '2-digit', minute: '2-digit' };
        case 'full':
          return {
            year: 'numeric',
            month: 'short',
            day: '2-digit',
            hour: '2-digit',
            minute: '2-digit',
            second: '2-digit',
          };
        case 'short':
        default:
          return {
            year: 'numeric',
            month: 'short',
            day: '2-digit',
            hour: '2-digit',
            minute: '2-digit',
          };
      }
    })();

    return new Intl.DateTimeFormat('en-GB', options).format(date);
  }
}