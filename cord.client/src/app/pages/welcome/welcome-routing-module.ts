import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';

import { Welcome } from './welcome';

const routes: Routes = [
  { path: '', component: Welcome },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class WelcomeRoutingModule {}
