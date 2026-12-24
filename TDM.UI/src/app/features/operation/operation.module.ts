import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OperationRoutingModule } from './operation-routing.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ToastModule } from 'primeng/toast';
import { SharedModule } from '../../shared/shared.module';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { ToolbarModule } from 'primeng/toolbar';
import { DialogModule } from 'primeng/dialog';
import { InputNumberModule } from 'primeng/inputnumber';
import { GateService } from './services/gate.service';
import { ConfirmationService, MessageService } from 'primeng/api';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { GateInComponent } from './components/gate-in/gate-in.component';
import { GateInListComponent } from './components/gate-in/gate-in-list/gate-in-list.component';
import { GateOutComponent } from './components/gate-out/gate-out.component';
import { GateOutListComponent } from './components/gate-out/gate-out-list/gate-out-list.component';
import { WeighBridgeComponent } from './components/weigh-bridge/weigh-bridge.component';
import { WeighBridgeListComponent } from './components/weigh-bridge/weigh-bridge-list/weigh-bridge-list.component';
import { WeighBridgeService } from './services/weigh-bridge.service';
import { DischargeComponent } from './components/discharge/discharge.component';
import { DischargeListComponent } from './components/discharge/discharge-list/discharge-list.component';
import { OperationPlanningComponent } from './components/operation-planning/operation-planning.component';
import { OperationPlanningListComponent } from './components/operation-planning/operation-planning-list/operation-planning-list.component';
import { OperationPlanningService } from './services/operation-planning.service';
import { DischargeService } from './services/discharge.service';
import { CargoArrivalComponent } from './components/cargo-arrival/cargo-arrival.component';
import { CargoArrivalListComponent } from './components/cargo-arrival/cargo-arrival-list/cargo-arrival-list.component';
import { CargoArrivalService } from './services/cargo-arrival.service';
import { OperationAggregationService } from './services/operation-aggregation.service';
import { OperationAggregationComponent } from './components/operation-aggregation/operation-aggregation.component';
import { ChangePackageComponent } from './components/change-package/change-package.component';
import { AutoCompleteModule } from 'primeng/autocomplete';
import { StoreReceiptRequestComponent } from './components/store-receipt-request/store-receipt-request.component';
import { StoreReceiptRequestService } from './services/store-receipt-request.service';
import { StuffComponent } from './components/stuff/stuff.component';
import { StuffService } from './services/stuff.service';
import { DeclarationService } from './services/declaration.service';
import { ExitFromStoreListComponent } from './components/exit-from-store-list/exit-from-store-list.component';
import { ExitFromStoreComponent } from './components/exit-from-store-list/exit-from-store/exit-from-store.component';
import { DeclarationItemService } from './services/declaration-item.service';
import { SendDischargeComponent } from './components/discharge/send-discharge/send-discharge.component';
import { VesselDischargeComponent } from './components/vessel-discharge/vessel-discharge.component';
import { VesselDischargeListComponent } from './components/vessel-discharge/vessel-discharge-list/vessel-discharge-list.component';
import { VesselDischargeService } from './services/vessel-discharge.service';
import { ManifestService } from './services/manifest.service';
import { SendVesselDischargeComponent } from './components/vessel-discharge/send-vessel-discharge/send-vessel-discharge.component';
import { LoadingPermitComponent } from './components/loading-permit/loading-permit.component';
import { LoadingPermitService } from './services/loading-permit.service';
import { VesselLoadingPermitComponent } from './components/vessel-loading-permit/vessel-loading-permit.component';
import { VesselLoadingPermitService } from './services/vessel-loading-permit.service';
import { BasicInformationService } from '../basic-information/services/basic-information.service';
import { I18nModule } from '../../core/i18n/i18n.module';
import { StoreExitDocumentComponent } from './components/store-exit-document/store-exit-document.component';
import { StoreExitDocumentListComponent } from './components/store-exit-document/store-exit-document-list.component';
import { ValidateStoreExitDocumentComponent } from './components/store-exit-document/validate-store-exit-document.component';
import { VoyageLoadingCompletionComponent } from './components/voyage-loading-completion/voyage-loading-completion.component';
import { VoyageDischargingCompletionComponent } from './components/voyage-discharging-completion/voyage-discharging-completion.component';
import { VoyageCompletionService } from './services/voyage-completion.service';

@NgModule({
  declarations: [    
    GateInComponent,
    GateInListComponent,
    GateOutComponent,
    GateOutListComponent,
    WeighBridgeComponent,
    WeighBridgeListComponent,
    DischargeComponent,
    DischargeListComponent,
    OperationPlanningComponent,
    OperationPlanningListComponent,
    CargoArrivalComponent,
    CargoArrivalListComponent,
    OperationAggregationComponent,
    ChangePackageComponent,
    StoreReceiptRequestComponent,
    StuffComponent,
    ExitFromStoreListComponent,
    ExitFromStoreComponent,
    SendDischargeComponent,
    VesselDischargeComponent,
    VesselDischargeListComponent,
    SendVesselDischargeComponent,
    LoadingPermitComponent,
    VesselLoadingPermitComponent,
    StoreExitDocumentComponent,
    StoreExitDocumentListComponent,
    ValidateStoreExitDocumentComponent,
    VoyageLoadingCompletionComponent,
    VoyageDischargingCompletionComponent
  ],
  imports: [
    CommonModule,
    I18nModule,
    OperationRoutingModule,
    ReactiveFormsModule,
    FormsModule,
    ToastModule,
    SharedModule,
    ButtonModule,
    TableModule,
    ToolbarModule,
    DialogModule,
    InputNumberModule,
    ConfirmDialogModule,
    AutoCompleteModule,
  ],
  providers: [
    BasicInformationService,
    DeclarationService,
    DeclarationItemService,
    GateService,
    ConfirmationService,
    MessageService,
    WeighBridgeService,
    OperationPlanningService,
    DischargeService,
    CargoArrivalService,
    OperationAggregationService,
    StoreReceiptRequestService,
    StuffService,
    VesselDischargeService,
    ManifestService,
    LoadingPermitService,
    VesselLoadingPermitService,
    VoyageCompletionService
  ]
})
export class OperationModule { }
