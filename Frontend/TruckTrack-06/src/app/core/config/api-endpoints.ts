import { environment } from '../../../environments/environment';

const api = environment.apiUrl;
const hubs = environment.hubsUrl;

export const ApiEndpoints = {
  auth: {
    login: `${api}/auth/login`,
    register: `${api}/auth/register`,
    changePassword: `${api}/auth/change-password`,
    forgotPassword: `${api}/auth/forgot-password`,
    resetPassword: `${api}/auth/reset-password`,
  },
  users: {
    base: `${api}/users`,
    me: `${api}/users/me`,
    byId: (id: number) => `${api}/users/${id}`,
    profile: (id: number) => `${api}/users/${id}/profile`,
    photo: (id: number) => `${api}/users/${id}/photo`,
    role: (id: number) => `${api}/users/${id}/role`,
    toggleStatus: (id: number) => `${api}/users/${id}/toggle-status`,
  },
  trips: {
    base: `${api}/trips`,
    byId: (id: number) => `${api}/trips/${id}`,
    assign: (id: number) => `${api}/trips/${id}/assign`,
    dispatch: (id: number) => `${api}/trips/${id}/dispatch`,
    complete: (id: number) => `${api}/trips/${id}/complete`,
    cancel: (id: number) => `${api}/trips/${id}/cancel`,
    start: (id: number) => `${api}/trips/${id}/start`,
    my: `${api}/trips/my`,
    myById: (id: number) => `${api}/trips/my/${id}`,
    report: `${api}/trips/report`,
  },
  tripStops: {
    base: (tripId: number) => `${api}/trips/${tripId}/stops`,
    byId: (tripId: number, stopId: number) => `${api}/trips/${tripId}/stops/${stopId}`,
    reorder: (tripId: number) => `${api}/trips/${tripId}/stops/reorder`,
    arrive: (tripId: number, stopId: number) =>
      `${api}/trips/${tripId}/stops/${stopId}/arrive`,
    proofOfDelivery: (tripId: number, stopId: number) =>
      `${api}/trips/${tripId}/stops/${stopId}/proof-of-delivery`,
  },
  trucks: {
    base: `${api}/trucks`,
    byId: (id: number) => `${api}/trucks/${id}`,
    available: `${api}/trucks/available`,
    toggleStatus: (id: number) => `${api}/trucks/${id}/toggle-status`,
  },
  customers: {
    base: `${api}/customers`,
    byId: (id: number) => `${api}/customers/${id}`,
    deactivate: (id: number) => `${api}/customers/${id}/deactivate`,
  },
  zones: {
    base: `${api}/zones`,
    byId: (id: number) => `${api}/zones/${id}`,
    byType: (type: string) => `${api}/zones/by-type/${type}`,
    byCustomer: (customerId: number) => `${api}/zones/by-customer/${customerId}`,
    checkPoint: `${api}/zones/check-point`,
  },
  dashboard: {
    admin: `${api}/dashboard/admin`,
    driver: `${api}/dashboard/driver`,
  },
  tracking: {
    pings: `${api}/tracking/pings`,
    live: `${api}/tracking/live`,
    route: (tripId: number) => `${api}/tracking/trips/${tripId}/route`,
  },
  publicTracking: {
    byToken: (token: string) => `${api}/publictracking/${encodeURIComponent(token)}`,
  },
  alerts: {
    base: `${api}/alerts`,
    acknowledge: (id: number) => `${api}/alerts/${id}/acknowledge`,
    resolve: (id: number) => `${api}/alerts/${id}/resolve`,
  },
  notifications: {
    base: `${api}/notifications`,
    unread: `${api}/notifications/unread`,
    unreadCount: `${api}/notifications/unread-count`,
    read: (id: number) => `${api}/notifications/${id}/read`,
    readAll: `${api}/notifications/read-all`,
  },
  reports: {
    tripsPdf: `${api}/reports/trips/pdf`,
    tripsExcel: `${api}/reports/trips/excel`,
  },
  hubs: {
    tracking: `${hubs}/tracking`,
    notifications: `${hubs}/notifications`,
  },
  auditLogs: {
    base: `${api}/auditlogs`,
  },
} as const;