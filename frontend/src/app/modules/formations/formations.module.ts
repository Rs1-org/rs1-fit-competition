import { NgModule } from '@angular/core';
import { FormationsRoutingModule } from './formations-routing.module';
import { FormationMarkForm } from '../../components/formation-mark-form/formation-mark-form';
import { FormationForm } from '../../components/formation-form/formation-form';
import { FormationMarkList } from '../../pages/formation-mark-list/formation-mark-list';
import { FormationList } from '../../pages/formation-list/formation-list';
import { PositionList } from '../../pages/position-list/position-list';
import { SubPositionList } from '../../pages/subposition-list/subposition-list';
import { Modal } from '../../shared/components/modal/modal';
import { InputBox } from '../../shared/components/input-box/input-box';
import { ReactiveFormsModule } from '@angular/forms';
import { Button } from '../../shared/components/button/button';
import { Dropdown } from '../../shared/components/dropdown/dropdown';
import { CommonModule } from '@angular/common';
import { GenericListComponent } from '../../generic/generic-list/generic-list.component';
import { GenericSearch } from '../../generic/generic-search/generic-search';
import { Skeleton } from '../../shared/components/skeleton/skeleton';
import { ErrorBanner } from '../../shared/components/error-banner/error-banner';
import { PositionForm } from '../../components/position-form/position-form';
import { SubPositionForm } from '../../components/subposition-form/subposition-form';

/** Lazy feature area: formations, formation marks, positions and sub-positions. */
@NgModule({
  declarations: [
    FormationMarkForm,
    FormationForm,
    FormationMarkList,
    FormationList,
    PositionList,
    SubPositionList,
  ],
  imports: [
    FormationsRoutingModule,
    Button,
    CommonModule,
    Dropdown,
    ErrorBanner,
    GenericListComponent,
    GenericSearch,
    InputBox,
    Modal,
    PositionForm,
    ReactiveFormsModule,
    Skeleton,
    SubPositionForm,
  ],
})
export class FormationsModule {}
