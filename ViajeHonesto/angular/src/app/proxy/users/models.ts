import type { NotificationFrequency } from './notification-frequency.enum';

export interface MyUserProfileDto {
  notificationPreference: NotificationPreferenceDto;
  photo: ProfilePhotoDto;
}

export interface NotificationPreferenceDto {
  onScreen: boolean;
  email: boolean;
  frequency?: NotificationFrequency;
}

export interface ProfilePhotoDto {
  contentType?: string;
  sizeInBytes: number;
}

export interface UpdateNotificationPreferenceDto {
  onScreen: boolean;
  email: boolean;
  frequency?: NotificationFrequency;
}
