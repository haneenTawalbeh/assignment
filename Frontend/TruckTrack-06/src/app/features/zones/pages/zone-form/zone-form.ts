import { Component, ElementRef, OnChanges, OnDestroy, SimpleChanges, afterNextRender, effect, inject, input, output, signal, viewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { merge } from 'rxjs';
import type * as Leaflet from 'leaflet';
import { ToastService } from '../../../../core/services/toast.service';
import { ZONE_TYPES, ZoneType } from '../../../../core/models/enums.model';
import { Customer } from '../../../customers/models/customer.model';
import { Zone } from '../../models/zone.model';
import { ZoneService } from '../../services/zone.service';


const ZONE_COLORS: Record<string, string> = {
  Delivery: '#0284c7',
  Warehouse: '#334155',
  Restricted: '#dc2626',
};

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-zone-form',
  styleUrl: './zone-form.css',
  templateUrl: './zone-form.html',
})
export class ZoneForm implements OnChanges, OnDestroy {
  readonly zone = input<Zone | null>(null); // الزون اللي بنعدلها (null = إضافة)
  readonly zones = input<Zone[]>([]); // كل الزونات عشان نرسمها عالخريطة
  readonly customers = input<Customer[]>([]);
  readonly saved = output<void>();
  readonly closed = output<void>();

  private readonly service = inject(ZoneService);
  private readonly toast = inject(ToastService);
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly mapEl = viewChild.required<ElementRef<HTMLElement>>('map');
  private L?: typeof Leaflet;
  private map?: Leaflet.Map;
  private circle?: Leaflet.Circle;
  private zonesLayer?: Leaflet.LayerGroup;
  private fitted = false;
  private destroyed = false;

  readonly types = ZONE_TYPES;
  readonly saving = signal(false);
  private readonly mapReady = signal(false);

  readonly form = inject(FormBuilder).nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    type: ['Delivery' as ZoneType],
    customerId: [0],
    latitude: [31.9539, [Validators.required, Validators.min(-90), Validators.max(90)]], // عمّان
    longitude: [35.9106, [Validators.required, Validators.min(-180), Validators.max(180)]],
    radiusMeters: [200, [Validators.required, Validators.min(1)]],
  });

  constructor() {
    const { latitude, longitude } = this.form.controls;
    this.form.valueChanges.pipe(takeUntilDestroyed()).subscribe(() => this.drawCircle());
    merge(latitude.valueChanges, longitude.valueChanges)
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.showCenter());
    
    effect(() => this.drawZones(this.mapReady(), this.zones(), this.zone()));
    
    afterNextRender(() => void this.initMap());
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (!changes['zone']) return;
    const z = this.zone();
    if (!z) return this.reset();
    this.form.patchValue({ ...z, customerId: z.customerId ?? 0 });
    this.map?.setView([z.latitude, z.longitude], 14);
    this.host.nativeElement.scrollIntoView?.({ behavior: 'smooth', block: 'start' });
  }

  ngOnDestroy(): void {
    this.destroyed = true;
    this.map?.remove();
  }

  save(): void {
    if (this.form.invalid) return this.form.markAllAsTouched();
    const v = this.form.getRawValue();
    if (v.type === 'Delivery' && !Number(v.customerId)) {
      this.toast.warning('Choose a customer for a Delivery zone.');
      return;
    }
    
    const body = { ...v, customerId: v.type === 'Delivery' ? Number(v.customerId) : null };
    const current = this.zone();
    this.saving.set(true);
    (current ? this.service.update(current.id, body) : this.service.create(body)).subscribe({
      next: () => {
        this.saving.set(false);
        this.toast.success(current ? 'Zone updated.' : 'Zone added.');
        this.reset();
        this.saved.emit();
      },
      error: () => this.saving.set(false),
    });
  }

  reset(): void {
    const center = this.map?.getCenter().wrap();
    this.form.reset(center ? { latitude: +center.lat.toFixed(6), longitude: +center.lng.toFixed(6) } : {});
  }

  private async initMap(): Promise<void> {
    const module = await import('leaflet');
    const L = ((module as unknown as { default?: typeof Leaflet }).default ?? module) as typeof Leaflet;
    if (this.destroyed) return;
    this.L = L;
    const { latitude, longitude, radiusMeters } = this.form.getRawValue();
    this.map = L.map(this.mapEl().nativeElement).setView([latitude, longitude], 13);
    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: '&copy; OpenStreetMap contributors',
    }).addTo(this.map);
    this.zonesLayer = L.layerGroup().addTo(this.map);
    this.circle = L.circle([latitude, longitude], { radius: radiusMeters, dashArray: '6 6', interactive: false }).addTo(this.map);
    this.map.on('click', (e: Leaflet.LeafletMouseEvent) => {
      const point = e.latlng.wrap();
      this.form.patchValue({ latitude: +point.lat.toFixed(6), longitude: +point.lng.toFixed(6) });
    });
    this.drawCircle();
    this.mapReady.set(true);
  }

  private drawCircle(): void {
    const { latitude, longitude, radiusMeters, type } = this.form.getRawValue();
    if (!this.circle || !this.form.controls.latitude.valid || !this.form.controls.longitude.valid) return;
    this.circle.setLatLng([latitude, longitude]).setRadius(Math.max(1, radiusMeters || 1));
    this.circle.setStyle({ color: ZONE_COLORS[type] });
  }

  private showCenter(): void {
    const { latitude, longitude } = this.form.getRawValue();
    if (!this.map || !this.form.controls.latitude.valid || !this.form.controls.longitude.valid) return;
    if (!this.map.getBounds().contains([latitude, longitude])) this.map.panTo([latitude, longitude]);
  }

  private drawZones(ready: boolean, zones: Zone[], editing: Zone | null): void {
    const L = this.L;
    if (!ready || !L || !this.map || !this.zonesLayer) return;
    this.zonesLayer.clearLayers();

    for (const z of zones) {
      if (z.id === editing?.id) continue; 
      const color = ZONE_COLORS[z.type];
      
      const label = document.createElement('span');
      label.textContent = `${z.name} (${z.radiusMeters}m)`;
      L.circle([z.latitude, z.longitude], { radius: z.radiusMeters, color, weight: 1, fillOpacity: 0.25, interactive: false })
        .bindTooltip(label, { permanent: true, direction: 'center', className: `zone-label zone-${z.type.toLowerCase()}` })
        .addTo(this.zonesLayer);
    }

    
    if (!this.fitted && zones.length && !editing) {
      this.fitted = true;
      const bounds = L.latLngBounds(zones.map((z) => [z.latitude, z.longitude] as [number, number]));
      this.map.fitBounds(bounds, { padding: [60, 60], maxZoom: 14 });
    }
  }
}
