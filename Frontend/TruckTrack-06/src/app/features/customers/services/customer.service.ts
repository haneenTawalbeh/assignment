import { Injectable, inject } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { PageQuery, PagedResult } from '../../../core/models/pagination.model';
import { cleanParams, fetchAll } from '../../../core/utils/http.utils';
import { Customer, CustomerDetails, SaveCustomerRequest } from '../models/customer.model';

@Injectable({ providedIn: 'root' })
export class CustomerService {
  private readonly api = inject(ApiService);

  getCustomers(query: PageQuery & { isActive?: boolean | '' }) {
    return this.api.get<PagedResult<Customer>>('customers', { params: cleanParams(query) });
  }
  getAll(isActive?: boolean) {
    return fetchAll((pageNumber) => this.getCustomers({ pageNumber, pageSize: 50, isActive }));
  }
  getById(id: number) {
    return this.api.get<CustomerDetails>(`customers/${id}`);
  }
  create(body: SaveCustomerRequest) {
    return this.api.post<CustomerDetails>('customers', body);
  }
  update(id: number, body: SaveCustomerRequest) {
    return this.api.put<CustomerDetails>(`customers/${id}`, body);
  }
  deactivate(id: number) {
    return this.api.post<CustomerDetails>(`customers/${id}/deactivate`, {});
  }
  delete(id: number) {
    return this.api.delete<void>(`customers/${id}`);
  }
}
