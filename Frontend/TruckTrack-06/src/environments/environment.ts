export const environment = {
  production: false,
  // Backend API (TruckTrack.API -> launchSettings.json, https profile)
  apiUrl: 'https://localhost:7059/api',
  // SignalR hubs: /hubs/tracking and /hubs/notifications (used by signalr.service.ts)
  hubsUrl: 'https://localhost:7059/hubs',
  // Browser Geolocation: how often the driver sends a location ping (bonus 10.1)
  geolocationIntervalMs: 10000,
};
