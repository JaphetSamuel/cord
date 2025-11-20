import { NgModule } from '@angular/core';

import { WelcomeRoutingModule } from './welcome-routing-module';

import { Welcome } from './welcome';

@NgModule({
  imports: [WelcomeRoutingModule],
  declarations: [Welcome],
  exports: [Welcome]
})
export class WelcomeModule {}
