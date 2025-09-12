import { TechnicalModel } from "./technical.model";

export interface TicketModel {
    id: string;
    title: string;
    description: string;
    serviceCategoryId: string;
    serviceCategory: ServiceCategoryModel;
    user: UserModel;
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

export interface UserModel{
    name:string
}

