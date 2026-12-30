import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

interface ServiceItem {
  title: string;
  description: string;
  iconClass: string;
}

@Component({
  selector: 'app-services',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './services.html',
  styleUrl: './services.css',
})
export class Services {
  readonly services: ServiceItem[] = [
    {
      title: 'Real-Time Dispatch & Live Map',
      description:
        'Assign available trucks and drivers, prevent scheduling conflicts, and watch moving trucks without refreshing.',
      iconClass: 'bi bi-broadcast text-info',
    },
    {
      title: 'Customer Public Tracking Links',
      description:
        'Share a secure, read-only link for each trip so customers see status, stops, last location, and ETA without logging in.',
      iconClass: 'bi bi-link-45deg text-info',
    },
    {
      title: 'Automated Safety Alerts',
      description:
        'Instant alerts for speeding (>90 km/h) and entering restricted zones, with acknowledge and resolve workflows.',
      iconClass: 'bi bi-shield-exclamation text-danger',
    },
    {
      title: 'Reports & KPI Dashboards',
      description:
        'Track on-time rate, completed trips, and alerts, and export trip reports as PDF or Excel files.',
      iconClass: 'bi bi-file-earmark-bar-graph text-success',
    },
  ];
}