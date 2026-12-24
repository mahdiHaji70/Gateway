import { Component } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MessageService } from 'primeng/api';
import { showApiError } from '../../../../shared/services/api-error-handler.service';
import { BasicInformationService } from '../../services/basic-information.service';
import { TransportType } from '../../models/transport-type.model';

@Component({
  selector: 'app-transport-type',
  templateUrl: './transport-type.component.html',
  styleUrl: './transport-type.component.scss'
})
export class TransportTypeComponent {
  id?: string;

  form = new FormGroup({
    name: new FormControl<string>('', { nonNullable: true })
  });

  constructor(
    private basicInformationService: BasicInformationService,
    private messageService: MessageService,
    private route: ActivatedRoute,
    private router: Router) { }

  ngOnInit() {
    this.route.params.subscribe((params: any) => {
      if (!params.id) return;

      this.id = params.id;
      this.basicInformationService.getById('TransportTypes', this.id!).subscribe({
        next: (res: any) => this.form.patchValue(res.data),
        error: (error: any) => showApiError(this.messageService, error)
      });
    });
  }

  onSubmit(): void {
    if (this.form.invalid) return;

    const transportType = new TransportType(this.form.controls.name.value, this.id);
    const action$ = this.id
      ? this.basicInformationService.putBasicInformation('TransportTypes', transportType)
      : this.basicInformationService.postBasicInformation('TransportTypes', transportType);

    action$.subscribe({
      next: () => {
        this.messageService.add({ severity: 'success', summary: `Successfully ${this.id ? 'updated' : 'added'}` });
        this.router.navigate(['/transport-type-list']);
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }
}
