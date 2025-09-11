export interface TicketModel {
    id: string;
    title: string;
    description: string;
    serviceCategoryId: string;
    serviceCategory: ServiceCategoryModel;
    userId: string;
    technicalId: string;
    technical: TechnicalModel;
    status: string;
    createdAt: Date;
    updatedAt: Date;
}        
export interface ServiceCategoryModel {
    id: string;
    name: string;
    price: number;
    status: boolean;
}

export interface TechnicalModel{
    id: string;
    name: string;
    email: string;
    createdAt: Date;
    updatedAt: Date;
    schedules: string[];
}
