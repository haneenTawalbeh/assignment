import { environment } from '../../../environments/environment';


export function fileUrl(path: string): string {
  if (!path.startsWith('/')) return path;
  return environment.apiUrl.replace(/\/api$/, '') + path;
}
