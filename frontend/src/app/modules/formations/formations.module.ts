import { NgModule } from '@angular/core';
import { FormationsRoutingModule } from './formations-routing.module';
import { FormationMarkForm } from '../../components/formation-mark-form/formation-mark-form';
import { FormationForm } from '../../components/formation-form/formation-form';
import { FormationMarkList } from '../../pages/formation-mark-list/formation-mark-list';
import { FormationList } from '../../pages/formation-list/formation-list';
import { PositionList } from '../../pages/position-list/position-list';
import { SubPositionList } from '../../pages/subposition-list/subposition-list';

/** Lazy feature area: formations, formation marks, positions and sub-positions. */
@NgModule({
  imports: [
    FormationsRoutingModule,
    FormationMarkForm,
    FormationForm,
    FormationMarkList,
    FormationList,
    PositionList,
    SubPositionList,
  ],
})
export class FormationsModule {}
