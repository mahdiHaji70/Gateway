import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MessageService } from 'primeng/api';
import { showApiError } from '../../../../shared/services/api-error-handler.service';
import { BasicInformationService } from '../../services/basic-information.service';
import { StoreExitDocumentState } from '../../models/store-exit-document-state.model';

@Component({
  selector: 'app-store-exit-document-state',
  templateUrl: './store-exit-document-state.component.html',
  styleUrl: './store-exit-document-state.component.scss'
})
export class StoreExitDocumentStateComponent {
  id?: string;
  form = new FormGroup({
    code: new FormControl<string>('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(50)] }),
    name: new FormControl<string>('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(200)] })
  });

  constructor(
    private basicInformationService: BasicInformationService,
    private messageService: MessageService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.route.params.subscribe((params: any) => {
      if (!params.id) return;

      this.id = params.id;
      this.basicInformationService.getById('StoreExitDocumentStates', this.id).subscribe({
        next: (response: any) => {
          this.form.patchValue(response.data);
          if (this.isSystemStateCode(response.data.code)) {
            this.form.controls.code.disable();
          }
        },
        error: (error: any) => showApiError(this.messageService, error)
      });
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const formValue = this.form.getRawValue();
    const state = new StoreExitDocumentState(formValue.code, formValue.name, this.id);
    const action$ = this.id
      ? this.basicInformationService.putBasicInformation('StoreExitDocumentStates', state)
      : this.basicInformationService.postBasicInformation('StoreExitDocumentStates', state);

    action$.subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: `Successfully ${this.id ? 'updated' : 'added'}`
        });
        this.router.navigate(['/store-exit-document-state-list']);
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }

  private isSystemStateCode(code: string | null | undefined): boolean {
    return ['issued', 'validated', 'cancelled'].includes(code?.toLowerCase() ?? '');
  }
}
