
export class ApiEndpoints {

  //public static readonly BASE_URL = 'http://localhost:5201/api';
  public static readonly BASE_URL = 'https://localhost:7032/api';
  public static readonly BASE_AUTH_URL = 'https://localhost:7202/api/Auth';
  public static readonly BASE_GATEWAY_URL = 'https://localhost:7144/api';

  //For BASE_URL
  public static readonly Traffic = `${this.BASE_URL}/Traffic`;
  public static readonly Traffic_GET_ALL = `${this.BASE_URL}/Traffic/GetAll`;

  public static readonly Declarations = `${this.BASE_URL}/Declarations`;
  public static readonly Request_Ipas_Declaration_Id = `${this.BASE_URL}/Declarations/request-ipas-declaration-id`;
  public static readonly Request_Ipas_Declaration_Items = `${this.BASE_URL}/DeclarationItems/request-ipas-declaration-items`;
  public static readonly Store_Receipt_Issue_Request = `${this.BASE_URL}/IssueRequestStoreReceipt`;
  public static readonly Manifests = `${this.BASE_URL}/Manifests`;
  public static readonly TDM_Voyages = `${this.BASE_URL}/Voyages`;
  public static readonly Tally_Quantity_Variances = `${this.BASE_URL}/TallyQuantityVariances`;
  public static readonly Declaration_Items = `${this.BASE_URL}/DeclarationItems`;
  public static readonly Declaration_Container = `${this.BASE_URL}/DeclarationContainer`;
  public static readonly Get_Declaration_Items_By_Declaration_Id = `${this.BASE_URL}/declarationItems/get_by_declaration_id`;
  public static readonly Get_Declaration_Container_By_Declaration_Item_Id = `${this.BASE_URL}/DeclarationContainer/GetByDeclarationItem`;
  public static readonly Declaration_Container_Info = `${this.BASE_URL}/DeclarationContainerInfo`;
  public static readonly Get_Declaration_Container_Info_By_Declaration_Container_Id = `${this.BASE_URL}/DeclarationContainerInfo/GetByDeclarationContainer`;

  public static readonly Gate = `${this.BASE_URL}/GateEvent`;  
  public static readonly Get_Vehicles_By_Type = `${this.BASE_URL}/Vehicle/GetByVehicleType`;

  public static readonly Weight_Bridge = `${this.BASE_URL}/WeightBridge`;  
  public static readonly Terminal_Discharges = `${this.BASE_URL}/TerminalDischarges`;  
  public static readonly Vessel_Discharges = `${this.BASE_URL}/VesselDischarges`;
  public static readonly Vessel_Discharges_By_Manifest_Item = `${this.BASE_URL}/VesselDischarges/by-manifest-item`;
  public static readonly Manifest_Items_Lookup = `${this.BASE_URL}/Manifests/items-lookup`;
  public static readonly Manifest_Item_By_Id = `${this.BASE_URL}/Manifests/items`;
  public static readonly Operation_Planning = `${this.BASE_URL}/OperationPlanning`;  
  public static readonly Cargo_Arrival_Declaration = `${this.BASE_URL}/CargoArrivalDeclaration`;    
  public static readonly Operation_Aggregation = `${this.BASE_URL}/OperationAggregation`;    
  public static readonly Store_Receipt_Request = `${this.BASE_URL}/StoreReceiptRequest`;    
  public static readonly Store_Receipt = `${this.BASE_URL}/StoreReceipt`;    
  public static readonly Store_Exit_Documents = `${this.BASE_URL}/StoreExitDocuments`;
  public static readonly Stuff = `${this.BASE_URL}/Stuff`; 
  public static readonly LoadingPermit = `${this.BASE_URL}/LoadingPermits`;
  public static readonly VesselLoadingPermit = `${this.BASE_URL}/VesselLoadingPermits`; 
  
  //For BASE_GATEWAY_URL
  public static readonly Goodway_Bill = `${this.BASE_GATEWAY_URL}/PMO/GetGoodwayBill`; 
  public static readonly Discharge_Permit = `${this.BASE_GATEWAY_URL}/PMO/GetDischargePermit`; 
  public static readonly Issue_Request = `${this.BASE_GATEWAY_URL}/PMO/GetIssueRequest`; 
  public static readonly Voyages = `${this.BASE_GATEWAY_URL}/PMO/GetVoyages`; 
  public static readonly Store_Receipts = `${this.BASE_GATEWAY_URL}/PMO/GetStoreReceipts`; 
  public static readonly Last_Discharge_Permits_Date = `${this.BASE_GATEWAY_URL}/TDM/GetDischargePermitsLastDate`; 
  public static readonly Last_Goodway_Bills_Date = `${this.BASE_GATEWAY_URL}/TDM/GetGoodwayBillsLastDate`; 
  public static readonly Last_Issue_Requests_Date = `${this.BASE_GATEWAY_URL}/TDM/GetIssueRequestsLastDate`; 
  public static readonly Last_Voyages_Date = `${this.BASE_GATEWAY_URL}/TDM/GetVoyagesLastDate`; 
  public static readonly Last_Store_receipts_Date = `${this.BASE_GATEWAY_URL}/TDM/GetStoreReceiptsLastDate`; 
  
  

}
 
