import type { MyUserProfileDto, UpdateNotificationPreferenceDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class UserProfileService {
  apiName = 'Default';
  

  deletePhoto = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: '/api/app/user-profile/photo',
    },
    { apiName: this.apiName,...config });
  

  get = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, MyUserProfileDto>({
      method: 'GET',
      url: '/api/app/user-profile',
    },
    { apiName: this.apiName,...config });
  

  getPhoto = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, Blob>({
      method: 'GET',
      responseType: 'blob',
      url: '/api/app/user-profile/photo',
    },
    { apiName: this.apiName,...config });
  

  updatePreferences = (input: UpdateNotificationPreferenceDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, MyUserProfileDto>({
      method: 'PUT',
      url: '/api/app/user-profile/preferences',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  uploadPhoto = (file: FormData, config?: Partial<Rest.Config>) =>
    this.restService.request<any, MyUserProfileDto>({
      method: 'POST',
      url: '/api/app/user-profile/upload-photo',
      body: file,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
