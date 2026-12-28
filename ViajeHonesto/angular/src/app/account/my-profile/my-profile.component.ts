import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';
import { ChangePasswordComponent, ManageProfileStateService } from '@abp/ng.account';
import { ProfileService, UpdateProfileDto } from '@abp/ng.account.core/proxy';
import { CoreModule, LocalizationService } from '@abp/ng.core';
import { ButtonComponent, ToasterService } from '@abp/ng.theme.shared';
import { finalize } from 'rxjs/operators';
import { MyUserProfileDto } from '../../proxy/users/models';
import { NotificationFrequency } from '../../proxy/users/notification-frequency.enum';
import { UserProfileService } from '../../proxy/users/user-profile.service';

type ProfileTab = 'datos' | 'preferencias' | 'password';

@Component({
  selector: 'app-my-profile',
  standalone: true,
  imports: [
    CommonModule,
    CoreModule,
    FormsModule,
    ChangePasswordComponent,
    ButtonComponent,
  ],
  templateUrl: './my-profile.component.html',
  styleUrls: ['./my-profile.component.scss'],
})
export class MyProfileComponent implements OnInit, OnDestroy {
  private readonly userProfileService = inject(UserProfileService);
  private readonly profileService = inject(ProfileService);
  private readonly manageProfileState = inject(ManageProfileStateService);
  private readonly localizationService = inject(LocalizationService);
  private readonly toasterService = inject(ToasterService);
  private readonly sanitizer = inject(DomSanitizer);

  readonly frequencyImmediate = NotificationFrequency.Immediate;
  readonly frequencyWeekly = NotificationFrequency.Weekly;

  selectedTab: ProfileTab = 'datos';
  profile: MyUserProfileDto | null = null;
  hidePasswordTab = false;
  identityProfileLoaded = false;

  displayName = '';
  userName = '';
  photoUrl: SafeUrl | null = null;

  preferences = {
    onScreen: true,
    email: false,
    frequency: NotificationFrequency.Immediate,
  };

  personalData: UpdateProfileDto = {};

  savingPersonalSettings = false;
  savingPreferences = false;
  uploadingPhoto = false;
  deletingPhoto = false;
  errorMessage: string | null = null;

  private photoObjectUrl: string | null = null;

  get hasPhoto(): boolean {
    return !!this.profile?.photo;
  }

  ngOnInit(): void {
    this.loadUserProfile();
    this.loadIdentityProfile();
  }

  ngOnDestroy(): void {
    this.revokePhotoPreview();
  }

  selectTab(tab: ProfileTab): void {
    this.selectedTab = tab;
    this.errorMessage = null;
  }

  onPhotoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';

    if (!file) {
      return;
    }

    if (!this.isAllowedPhotoFile(file)) {
      this.errorMessage = this.localizationService.instant('::Profile:InvalidPhotoFile');
      return;
    }

    this.errorMessage = null;
    this.uploadingPhoto = true;

    const formData = new FormData();
    formData.append('file', file, file.name);

    this.userProfileService
      .uploadPhoto(formData)
      .pipe(finalize(() => (this.uploadingPhoto = false)))
      .subscribe({
        next: dto => {
          this.profile = dto;
          this.loadPhotoPreview();
          this.toasterService.success(
            '::Profile:PhotoSavedSuccessfully',
            '::Profile:SuccessTitle',
            { life: 5000 },
          );
        },
      });
  }

  removePhoto(): void {
    this.errorMessage = null;
    this.deletingPhoto = true;

    this.userProfileService
      .deletePhoto()
      .pipe(finalize(() => (this.deletingPhoto = false)))
      .subscribe({
        next: () => {
          if (this.profile) {
            this.profile.photo = null!;
          }
          this.revokePhotoPreview();
          this.toasterService.success(
            '::Profile:PhotoRemovedSuccessfully',
            '::Profile:SuccessTitle',
            { life: 5000 },
          );
        },
      });
  }

  savePersonalSettings(): void {
    if (!this.identityProfileLoaded || this.savingPersonalSettings) {
      return;
    }

    this.errorMessage = null;
    this.savingPersonalSettings = true;

    this.profileService
      .update({ ...this.personalData })
      .pipe(finalize(() => (this.savingPersonalSettings = false)))
      .subscribe({
        next: updated => {
          this.manageProfileState.setProfile(updated);
          this.personalData = this.toUpdateProfileDto(updated);
          this.displayName =
            [updated.name, updated.surname].filter(Boolean).join(' ') || updated.userName || '';
          this.userName = updated.userName || '';
          this.toasterService.success('AbpAccount::PersonalSettingsSaved', '::Profile:SuccessTitle', {
            life: 5000,
          });
        },
      });
  }

  savePreferences(): void {
    this.errorMessage = null;
    this.savingPreferences = true;

    this.userProfileService
      .updatePreferences({
        onScreen: this.preferences.onScreen,
        email: this.preferences.email,
        frequency: this.preferences.frequency,
      })
      .pipe(finalize(() => (this.savingPreferences = false)))
      .subscribe({
        next: dto => {
          this.profile = dto;
          this.toasterService.success(
            '::Profile:PreferencesSavedSuccessfully',
            '::Profile:SuccessTitle',
            { life: 5000 },
          );
        },
      });
  }

  private loadUserProfile(): void {
    this.userProfileService.get().subscribe({
      next: dto => {
        this.profile = dto;
        this.preferences = {
          onScreen: dto.notificationPreference.onScreen,
          email: dto.notificationPreference.email,
          frequency: dto.notificationPreference.frequency ?? NotificationFrequency.Immediate,
        };

        if (dto.photo) {
          this.loadPhotoPreview();
        }
      },
    });
  }

  private loadIdentityProfile(): void {
    this.profileService
      .get()
      .pipe(finalize(() => (this.identityProfileLoaded = true)))
      .subscribe({
        next: profile => {
          // El formulario de contraseña de ABP lee el perfil desde este estado
          // compartido. La plantilla espera a esta carga antes de crearlo.
          this.manageProfileState.setProfile(profile);
          this.personalData = this.toUpdateProfileDto(profile);

          const fullName = [profile.name, profile.surname].filter(Boolean).join(' ');
          this.displayName = fullName || profile.userName || '';
          this.userName = profile.userName || '';
          this.hidePasswordTab = profile.hasPassword === false;
        },
      });
  }

  private toUpdateProfileDto(profile: {
    userName?: string;
    name?: string;
    surname?: string;
    email?: string;
    phoneNumber?: string;
    concurrencyStamp?: string;
  }): UpdateProfileDto {
    return {
      userName: profile.userName,
      name: profile.name,
      surname: profile.surname,
      email: profile.email,
      phoneNumber: profile.phoneNumber,
      concurrencyStamp: profile.concurrencyStamp,
    };
  }

  private loadPhotoPreview(): void {
    this.userProfileService.getPhoto().subscribe({
      next: blob => {
        this.revokePhotoPreview();
        this.photoObjectUrl = URL.createObjectURL(blob);
        this.photoUrl = this.sanitizer.bypassSecurityTrustUrl(this.photoObjectUrl);
      },
      error: () => {},
    });
  }

  private isAllowedPhotoFile(file: File): boolean {
    const allowedTypes = ['image/jpeg', 'image/png', 'image/webp'];
    return allowedTypes.includes(file.type) && file.size <= 2 * 1024 * 1024;
  }

  private revokePhotoPreview(): void {
    if (this.photoObjectUrl) {
      URL.revokeObjectURL(this.photoObjectUrl);
      this.photoObjectUrl = null;
    }
    this.photoUrl = null;
  }
}
