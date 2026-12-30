import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';

interface CustomerServiceItem {
  id: string;
  title: string;
  description: string;
  icon: string;
  badge: string;
  actionLabel: string;
}

@Component({
  selector: 'app-customer-services',
  standalone: true,
  imports: [RouterLink],
  styleUrl: './services.css',
  templateUrl: './services.html',
})
export class CustomerServices {
  private readonly authService = inject(AuthService);

  protected readonly currentUser = this.authService.currentUser;
  protected readonly displayName = computed(
    () => this.currentUser()?.fullName || this.currentUser()?.email || 'Customer',
  );

  protected readonly selectedService = signal<string | null>(null);
  protected readonly feedbackMessage = signal<string | null>(null);

  protected readonly services: CustomerServiceItem[] = [
    {
      id: 'freight-quote',
      title: 'Request Freight Quote',
      description: 'Submit a quick estimate request for road transport between warehouses.',
      icon: 'bi-calculator',
      badge: 'Standard',
      actionLabel: 'Request Quote',
    },
    {
      id: 'pickup-slot',
      title: 'Schedule Pickup Slot',
      description: 'Reserve a preferred loading window with the TruckTrack dispatch desk.',
      icon: 'bi-calendar-check',
      badge: 'Dispatch',
      actionLabel: 'Book Slot',
    },
    {
      id: 'shipment-status',
      title: 'Shipment Status Inquiry',
      description: 'Check active delivery milestones or open your public tracking link.',
      icon: 'bi-geo-alt',
      badge: 'Tracking',
      actionLabel: 'Check Status',
    },
  ];

  protected onRequestService(service: CustomerServiceItem): void {
    this.selectedService.set(service.id);
    this.feedbackMessage.set(
      `Demo request noted for "${service.title}". Full booking workflows remain off-platform in TruckTrack.`,
    );
  }

  protected onLogout(): void {
    this.authService.logout(true);
  }
}