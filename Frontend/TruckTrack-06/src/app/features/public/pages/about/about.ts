import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

interface RoleSummary {
  title: string;
  description: string;
  badgeClass: string;
}

@Component({
  selector: 'app-about',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './about.html',
  styleUrl: './about.css',
})
export class About {
  readonly heroImageUrl =
    'https://images.unsplash.com/photo-1586528116311-ad8dd3c8310d?auto=format&fit=crop&w=900&q=80';

  readonly roles: RoleSummary[] = [
    {
      title: 'Admin',
      description: 'Manages users, roles, trucks, zones, full dashboard, and exported reports.',
      badgeClass: 'bg-dark',
    },
    {
      title: 'Dispatcher',
      description: 'Plans trips, assigns available trucks and drivers, monitors live map, and resolves alerts.',
      badgeClass: 'bg-primary',
    },
    {
      title: 'Driver',
      description: 'Views assigned trips on mobile, starts trips, sends GPS pings, and captures proof of delivery.',
      badgeClass: 'bg-info text-dark',
    },
  ];
}