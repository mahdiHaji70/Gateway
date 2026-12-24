export const MenuLabelKeys: Record<string, string> = {
    Dashboard: 'menu.dashboard',
    'Sync With Ipas': 'menu.syncWithIpas',
    Operation: 'menu.operation',
    Discharge: 'menu.discharge',
    'Vessel Discharge': 'menu.vesselDischarge',
    'Store Exit Document': 'menu.storeExitDocument',
    'Voyage Loading Completion': 'menu.voyageLoadingCompletion',
    'Voyage Discharging Completion': 'menu.voyageDischargingCompletion',
    Document: 'menu.document',
    Manifest: 'menu.manifest',
    'Tally Quantity Variances': 'menu.tallyQuantityVariances',
    Declaration: 'menu.declaration',
    'Issue Request': 'menu.issueRequest',
    'Store Receipts': 'menu.storeReceipts',
    'Basic Information': 'menu.basicInformation',
    Commodity: 'menu.commodity',
    Package: 'menu.package',
    Contact: 'menu.contact',
    Country: 'menu.country',
    City: 'menu.city',
    Traffic: 'menu.traffic',
    'Container Type And Size': 'menu.containerTypeAndSize',
    Container: 'menu.container',
    'Store Type': 'menu.storeType',
    Store: 'menu.store',
    'Cargo Type': 'menu.cargoType',
    Terminal: 'menu.terminal',
    'User Terminal': 'menu.userTerminal',
    'Operation Type': 'menu.operationType',
    'Store Exit Document State': 'menu.storeExitDocumentState',
    'Transport Type': 'menu.transportType',
    Service: 'menu.service'
};

export const MenuItems = [
    {
        label: 'Sync With Ipas',
        icon: 'pi pi-sync',
        path: 'sync/sync-gateway'
    },
    {
        label: 'Operation',
        url: 'assets/images/warehouse.png',
        items: [
            // { label: 'Cargo Arrival', path: 'operation/cargo-arrival-list' },
            // { label: 'Gate In', path: 'operation/gate-in-list' },
            // { label: 'Gate Out', path: 'operation/gate-out-list' },
            // { label: 'Weigh Bridge', path: 'operation/weigh-bridge-list' },
             { label: 'Discharge', path: 'operation/discharge-list' },
             { label: 'Vessel Discharge', path: 'operation/vessel-discharge-list' },
             { label: 'Store Exit Document', path: 'operation/store-exit-document' },
             { label: 'Voyage Loading Completion', path: 'operation/voyage-loading-completion' },
             { label: 'Voyage Discharging Completion', path: 'operation/voyage-discharging-completion' },
            // { label: 'Operation Planning', path: 'operation/operation-planning-list' },
            // { label: 'Operation Aggregation', path: 'operation/operation-aggregation-list' },
            // { label: 'Change Package', path: 'operation/change-package' },
            // { label: 'Stuff', path: 'operation/stuff' },
            // { label: 'Store Receipt Request', path: 'operation/store-request' },
            // { label: 'Exit From Store', path: 'operation/exit-from-store-list' },

        ]
    },
    {
        label: 'Document',
        icon: 'pi pi-file',
        items: [
            { label: 'Manifest', path: 'document/manifest-list' },
            { label: 'Tally Quantity Variances', path: 'document/tally-quantity-variances' },
            { label: 'Declaration', path: 'document/declaration-list' },
            { label: 'Issue Request', path: 'document/store-receipt-issue-request' },
            { label: 'Store Receipts', path: 'document/store-receipts' },
            
        ]
    },
    {
        label: 'Basic Information',
        url: 'assets/images/basic-information-logo.png',
        icon: 'pi pi-pw pi-file',
        items: [
            { label: 'Commodity', path: 'commodity-list' },
            { label: 'Package', path: 'package-list' },
            { label: 'Contact', path: 'contact-list' },
            { label: 'Country', path: 'country-list' },
            { label: 'City', path: 'city-list' },
            { label: 'Traffic', path: 'traffic-list' },
            { label: 'Container Type And Size', path: 'container-type-and-size-list' },
            { label: 'Container', path: 'container-list' },
            { label: 'Store Type', path: 'store-type-list' },
            { label: 'Store', path: 'store-list' },
            { label: 'Cargo Type', path: 'cargo-type-list' },
            { label: 'Terminal', path: 'terminal-list' },
            { label: 'User Terminal', path: 'user-terminal-list' },
            { label: 'Operation Type', path: 'operation-type-list' },
            { label: 'Store Exit Document State', path: 'store-exit-document-state-list' },
            { label: 'Transport Type', path: 'transport-type-list' },
            { label: 'Service', path: 'service-list' },
            //{ label: 'Container Size', path: 'container-size-list' },
            //{ label: 'Terminal', path: 'terminal-list' },
            // { label: 'Declaration Type', path: 'declaration-type-list' },
            // { label: 'Container Type', path: 'container-type-list' },
            // { label: 'Vessel', path: 'vessel-list' },
            // { label: 'Wagon', path: 'wagon-list' },
            // { label: 'Truck', path: 'truck-list' },
            
        ]
    }

];
