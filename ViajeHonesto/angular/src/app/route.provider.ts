import { ReplaceableComponentsService, RoutesService, eLayoutType } from '@abp/ng.core';
import { inject, provideAppInitializer } from '@angular/core';
import { MyProfileComponent } from './account/my-profile/my-profile.component';

export const APP_ROUTE_PROVIDER = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];

function configureRoutes() {
  // Nuestra página de cuenta se monta en la misma ruta que trae ABP (/account/manage).
  const replaceableComponents = inject(ReplaceableComponentsService);
  replaceableComponents.add({
    key: 'Account.ManageProfileComponent',
    component: MyProfileComponent,
  });

  const routes = inject(RoutesService);
  routes.add([
    {
      path: '/',
      name: '::Menu:Home',
      iconClass: 'fas fa-home',
      order: 1,
      layout: eLayoutType.application,
    },
    {
      path: '/destinations',
      name: '::Menu:Destinations',
      iconClass: 'fas fa-map-marked-alt',
      order: 2,
      layout: eLayoutType.application,
    },
  ]);
}
