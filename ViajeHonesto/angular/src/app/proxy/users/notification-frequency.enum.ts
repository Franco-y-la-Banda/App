import { mapEnumToOptions } from '@abp/ng.core';

export enum NotificationFrequency {
  Immediate = 1,
  Weekly = 2,
}

export const notificationFrequencyOptions = mapEnumToOptions(NotificationFrequency);
