import { DatePipe } from '@angular/common';
import { Component, inject, input, output } from '@angular/core';
import { TRIP_BADGES, TripDetailsModel } from '../../models/trip.model';


@Component({
  imports: [DatePipe],
  selector: 'app-trip-details',
  styleUrl: './trip-details.css',
  templateUrl: './trip-details.html',
})
export class TripDetails {
  readonly trip = input.required<TripDetailsModel>();
  readonly truckLabel = input('—');
  readonly driverLabel = input('—');
  readonly closed = output<void>();
  readonly badges = TRIP_BADGES;
}
