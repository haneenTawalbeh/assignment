import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

interface FeatureCard {
  title: string;
  description: string;
  imageUrl: string;
  alt: string;
}

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  readonly heroImageUrl =
    'https://images.unsplash.com/photo-1601584115197-04ecc0da31d7?auto=format&fit=crop&w=1000&q=80';

  readonly features: FeatureCard[] = [
    {
      title: 'Live Fleet Map',
      description:
        'Monitor active trucks in real time over SignalR with automatic speeding and restricted-zone alerts.',
      imageUrl:
        'https://images.unsplash.com/photo-1519003722824-194d4455a60c?auto=format&fit=crop&w=800&q=80',
      alt: 'Live fleet tracking',
    },
    {
      title: 'Geofenced Delivery Zones',
      description:
        'Define Delivery, Warehouse, and Restricted zones with radius circles and automatic stop arrival detection.',
      imageUrl:
        'https://images.unsplash.com/photo-1586528116311-ad8dd3c8310d?auto=format&fit=crop&w=800&q=80',
      alt: 'Geofence warehouse zones',
    },
    {
      title: 'Proof of Delivery (POD)',
      description:
        'Drivers capture receiver name and delivery photo on mobile before closing every delivery stop.',
      imageUrl:
        'https://images.unsplash.com/photo-1566576912321-d58ddd7a6088?auto=format&fit=crop&w=800&q=80',
      alt: 'Proof of Delivery',
    },
  ];
}