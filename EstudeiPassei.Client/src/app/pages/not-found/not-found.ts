import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FooterComponent } from '../../components/layout/footer/footer';
import { IconComponent } from '../../components/ui/icon/icon.component';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink, FooterComponent, IconComponent],
  templateUrl: './not-found.html',
  styleUrl: './not-found.css',
})
export class NotFound {}
