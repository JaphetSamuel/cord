import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-root',
  standalone: false,
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  isCollapsed = false;

  navBkankZone = document.getElementsByClassName('nav-blank-zone')[0];

  menuTabs = [
    'chat','projet','settings','help'
  ];

  selectedMenuTab = signal('chat');

  onMenuTabClick(tab: string) {
    this.selectedMenuTab.set(tab);
  }
}
