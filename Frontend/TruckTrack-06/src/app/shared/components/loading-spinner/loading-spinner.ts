import { Component,input} from '@angular/core';

@Component({
  imports: [],
  selector: 'app-loading-spinner',
  styleUrl: './loading-spinner.css',
  templateUrl: './loading-spinner.html',
})
export class LoadingSpinner {
  label=input<string>('loading ...');
  fullscreen=input<boolean>(false);
  size=input<'sm' | 'md' | 'lg'>('md')

}
