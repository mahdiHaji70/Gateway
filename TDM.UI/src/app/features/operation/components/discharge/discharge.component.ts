import { Component } from '@angular/core';
import { showApiError } from '../../../../shared/services/api-error-handler.service';
import { FormControl, FormGroup } from '@angular/forms';
import { DropdownOption } from '../../../../shared/models/drop-down-option-model';
import { DischargeService } from '../../services/discharge.service';
import { MessageService } from 'primeng/api';
import { ActivatedRoute, Router } from '@angular/router';
import { BasicInformationService } from '../../../basic-information/services/basic-information.service';
import { Discharge } from '../../models/discharge.model';
import { DeclarationItemService } from '../../services/declaration-item.service';
import { LocalStorageService } from '../../../../shared/services/local-storage.service';

@Component({
  selector: 'app-discharge',
  templateUrl: './discharge.component.html',
  styleUrl: './discharge.component.scss'
})
export class DischargeComponent {
  id?: string;
  declarationItems: DropdownOption[] = [];
  stores: DropdownOption[] = [];
  transportTypes: DropdownOption[] = [];
  goodwayBillsRaw: any[] = [];
  goodwayBills: DropdownOption[] = [];

  form = new FormGroup({
    declarationItem: new FormControl<DropdownOption | undefined>(undefined),
    store: new FormControl<DropdownOption | undefined>(undefined),
    transportType: new FormControl<DropdownOption | undefined>(undefined),
    goodwayBill: new FormControl<DropdownOption | undefined>(undefined),
    dischargeDate: new FormControl<Date | undefined>(undefined),
    vehicleNumber: new FormControl<string | undefined>(''),
    packNumber: new FormControl<number | undefined>(0),
    weight: new FormControl<number | undefined>(0),
    volume: new FormControl<number | undefined>(0),
    isNonePalletized: new FormControl<boolean>(false),
    isDamaged: new FormControl<boolean>(false),
    isVoluminous: new FormControl<boolean>(false),
    isDangerous: new FormControl<boolean>(false),
    dangerousCode: new FormControl<string | undefined>(''),
    classification: new FormControl<string | undefined>(''),
    ignitionTemperature: new FormControl<number | undefined>(0),
    ignitionTemperatureUnit: new FormControl<string | undefined>(''),
  });

  /**
   *
   */
  constructor(private declarationItemService: DeclarationItemService,
    private dischargeService: DischargeService,
    private localStorageService: LocalStorageService,
    private messageService: MessageService,
    private router: Router,
    private route: ActivatedRoute,
    private basicInformationService: BasicInformationService) {
  }
  ngOnInit() {
    this.route.params.subscribe((params: any) => {
      if (params.id) {
        this.id = params.id;
        this.dischargeService.getById(this.id!).subscribe((res: any) => {
          const declarationOption = new DropdownOption(res.data.declarationItemId, res.data.ipasDeclarationNo);
          const storeOption = new DropdownOption(res.data.storeId, res.data.storeName);
          const transportTypeOption = new DropdownOption(res.data.transportTypeId, res.data.transportTypeName);
          const goodwayBillOption = new DropdownOption(res.data.waybillId,
            `WayBiil No: ${res.data.waybillNo} , Vehicle Number: ${res.data.vehicleNumber}`);
          this.loadGoodwayBills(declarationOption);
          
          this.form.setValue({
            declarationItem: declarationOption,
            store: storeOption,
            transportType: transportTypeOption,
            goodwayBill: goodwayBillOption,
            vehicleNumber: res.data.vehicleNumber,
            dischargeDate: new Date(res.data.dischargeDate),
            packNumber: res.data.packNB,
            weight: res.data.weight,
            volume: res.data.volume,
            isNonePalletized: res.data.isNonPalletized,
            isDamaged: res.data.isDamaged,
            isVoluminous: res.data.isVoluminous,
            isDangerous: res.data.isDangerous,
            dangerousCode: res.data.dangerousCode,
            classification: res.data.classification,
            ignitionTemperature: res.data.ignitionTemperature,
            ignitionTemperatureUnit: res.data.ignitionTemperatureUnit,

          });
          this.declarationItems = [declarationOption];
          this.stores = [storeOption];
          this.transportTypes = [transportTypeOption];
          this.goodwayBills = [goodwayBillOption];
        });
      } else {
        this.loadStores();
        this.loadTransportTypes();
        this.loadDeclarationItems();
      }

    });
  }

  loadDeclarationItems(search: string = '') {
    this.declarationItemService.getLookup(search).subscribe({
      next: (res: any) => {
        this.declarationItems = (res.data.items || []).map((item: any) => new DropdownOption(item.id, item.ipasDeclarationNo));
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }

  loadStores() {
    this.basicInformationService.getAll('Stores').subscribe({
      next: (res: any) => {
        this.stores = res.data.items.map((item: any) => new DropdownOption(item.id, item.name));
      },
      error: (error: any) => { }
    });
  }

  onStoreFilterChanged(search: string) {
    this.basicInformationService.getLookup('Stores', search).subscribe({
      next: (res: any) => {
        this.stores = res.data.items.map((item: any) => new DropdownOption(item.id, item.name));
      },
      error: (error: any) => { }
    });
  }

  loadTransportTypes(search: string = '') {
    this.basicInformationService.getLookup('TransportTypes', search).subscribe({
      next: (res: any) => {
        this.transportTypes = (res.data?.items || []).map((item: any) =>
          new DropdownOption(item.id, item.name));
      },
      error: (error: any) => showApiError(this.messageService, error)
    });
  }

  loadGoodwayBills(event: any) {
    if (!event?.name) {
      this.goodwayBillsRaw = [];
      this.goodwayBills = [];
      this.form.patchValue({ goodwayBill: undefined, vehicleNumber: '', packNumber: 0, weight: 0, volume: 0 });
      return;
    }

    if (this.form.controls.declarationItem.value?.id
      && this.form.controls.declarationItem.value.id !== event.id) {
      this.form.patchValue({ goodwayBill: undefined, vehicleNumber: '', packNumber: 0, weight: 0, volume: 0 });
    }

    this.dischargeService.getGoodwayBillsByDeclarationNo(event.name).subscribe({
      next: (res: any) => {        
        this.goodwayBillsRaw = res.data;
        this.goodwayBills = res.data.map((item: any) => new DropdownOption(item.waybillId,
          `WayBiil No: ${item.waybillNo} , Vehicle Number: ${item.vehicleNumber}`));
      },
      error: (error: any) => { }
    });
  }

  onGoodwayBillClear() {
    const declaration = this.form.controls.declarationItem.value;
    if (declaration) this.loadGoodwayBills(declaration);
  }

  updateFormFromGoodwayBill(event: any){
    if (!event?.id) {
      this.form.patchValue({ vehicleNumber: '', packNumber: 0, weight: 0, volume: 0 });
      return;
    }

    const selectedGoodwayBill = this.goodwayBillsRaw.find(item => item.waybillId == event.id);
    if (!selectedGoodwayBill) return;

    this.form.patchValue({
      vehicleNumber: selectedGoodwayBill.vehicleNumber,
      packNumber: selectedGoodwayBill.packNB,
      weight: selectedGoodwayBill.packNB * selectedGoodwayBill.weight,
      volume: selectedGoodwayBill.volume
    });
  }

  onSubmit() {
    if (!this.form.valid) {
      return;
    }
    
    var selectedGoodwayBill = this.goodwayBillsRaw.filter(item => item.waybillId == this.form.get('goodwayBill')?.value!.id!)[0];

    const discharge: Discharge = new Discharge(
      this.form.get('declarationItem')?.value!.id!,
      this.form.get('store')?.value!.id!,
      selectedGoodwayBill.waybillNo,
      selectedGoodwayBill.waybillId,
      this.form.get('dischargeDate')?.value!,
      this.form.get('vehicleNumber')?.value!,
      this.form.get('packNumber')?.value!,
      this.form.get('weight')?.value!,
      this.localStorageService.getItem('terminalCode')!,
      this.form.get('volume')?.value!,
      this.form.get('isNonePalletized')?.value!,
      this.form.get('isDamaged')?.value!,
      this.form.get('isVoluminous')?.value!,
      this.form.get('isDangerous')?.value!,
      this.form.get('dangerousCode')?.value!,
      this.form.get('classification')?.value!,
      this.form.get('ignitionTemperature')?.value!,
      this.form.get('ignitionTemperatureUnit')?.value!,
      this.id
    );
    discharge.transportTypeId = this.form.get('transportType')?.value?.id!;

    const dischargeAction$ = this.id
      ? this.dischargeService.putDischarge(discharge)
      : this.dischargeService.postDischarge(discharge);

    dischargeAction$
      .subscribe({
        next: (res: any) => {
          this.messageService.add({ severity: 'success', summary: `Successfully ${this.id ? 'updated' : 'added'}` });
          this.router.navigate(['/operation/discharge-list'])
        },
        error: (error: any) => {
          showApiError(this.messageService, error);
        }
      });

  }

  clearDangerousFields(event: any) {
    if (!event)
      this.form.patchValue({
        dangerousCode: '',
        classification: '',
        ignitionTemperature: 0,
        ignitionTemperatureUnit: '',
      });
  }

}
