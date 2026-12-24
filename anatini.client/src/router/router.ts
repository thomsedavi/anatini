import { createWebHistory, createRouter, type RouteRecordRaw } from 'vue-router'

import AboutView from '@/components/AboutView.vue';
import SignInView from '@/components/SignInView.vue';
import AccountView from '@/components/account/AccountView.vue';
import AccountPublicView from '@/components/account/AccountPublicView.vue';
import AccountPrivateView from '@/components/account/AccountPrivateView.vue';
import AccountSpacesView from '@/components/account/AccountSpacesView.vue';
import AccountRelationshipsView from '@/components/account/AccountRelationshipsView.vue';
import SignUpView from '@/components/SignUpView.vue';
import TagsView from '@/components/TagsView.vue';

import MainView from '@/components/main/MainView.vue';
import MainHomeView from '@/components/main/home/MainHomeView.vue';
import MainNotesView from '@/components/main/notes/MainNotesView.vue';
import MainEventsView from '@/components/main/events/MainEventsView.vue';
import MainWorksView from '@/components/main/works/MainWorksView.vue';

import UsersView from '@/components/users/UsersView.vue';
import UserView from '@/components/users/user/UserView.vue';
import UserAboutView from '@/components/users/user/about/UserAboutView.vue';
import UserNotesView from '@/components/users/user/notes/UserNotesView.vue';
import UserEventsView from '@/components/users/user/events/UserEventsView.vue';
import UserWorksView from '@/components/users/user/works/UserWorksView.vue';
import UserWorkView from '@/components/users/user/works/work/UserWorkView.vue';
import UserWorkCreateView from '@/components/users/user/works/work/UserWorkCreateView.vue';
import UserWorkEditView from '@/components/users/user/works/work/UserWorkEditView.vue';
import UserNoteView from '@/components/users/user/notes/note/UserNoteView.vue';
import UserNoteCreateView from '@/components/users/user/notes/note/UserNoteCreateView.vue';
import UserNoteEditView from '@/components/users/user/notes/note/UserNoteEditView.vue';
import UserEventView from '@/components/users/user/events/event/UserEventView.vue';
import UserEventCreateView from '@/components/users/user/events/event/UserEventCreateView.vue';
import UserEventEditView from '@/components/users/user/events/event/UserEventEditView.vue';
import UserEventOccurrenceView from '@/components/users/user/events/event/UserEventOccurrenceView.vue';
import UserSpacesView from '@/components/users/user/spaces/UserSpacesView.vue';
import UserSpaceCreateView from '@/components/users/user/spaces/space/UserSpaceCreateView.vue';

import SpaceView from '@/components/spaces/space/SpaceView.vue';
import SpaceAboutView from '@/components/spaces/space/about/SpaceAboutView.vue';
import SpaceCreateView from '@/components/spaces/space/SpaceCreateView.vue';
import SpaceEditView from '@/components/spaceEdit/SpaceEditView.vue';
import SpaceEditNoteCreateView from '@/components/spaceEdit/SpaceEditNoteCreateView.vue';
import SpaceEditDisplayView from '@/components/spaceEdit/SpaceEditDisplayView.vue';
import SpaceEditNoteEditView from '@/components/spaceEdit/SpaceEditNoteEditView.vue';
import SpaceEditNotesView from '@/components/spaceEdit/SpaceEditNotesView.vue';
import SpaceWorksView from '@/components/spaces/space/works/SpaceWorksView.vue';
import SpaceWorkView from '@/components/spaces/space/works/work/SpaceWorkView.vue';
import SpaceWorkCreateView from '@/components/spaces/space/works/work/SpaceWorkCreateView.vue';
import SpaceWorkEditView from '@/components/spaces/space/works/work/SpaceWorkEditView.vue';
import SpaceNotesView from '@/components/spaces/space/notes/SpaceNotesView.vue';
import SpaceNoteView from '@/components/spaces/space/notes/note/SpaceNoteView.vue';
import SpaceNoteCreateView from '@/components/spaces/space/notes/note/SpaceNoteCreateView.vue';
import SpaceNoteEditView from '@/components/spaces/space/notes/note/SpaceNoteEditView.vue';
import SpaceEventsView from '@/components/spaces/space/events/SpaceEventsView.vue';
import SpaceEventView from '@/components/spaces/space/events/event/SpaceEventView.vue';
import SpaceEventCreateView from '@/components/spaces/space/events/event/SpaceEventCreateView.vue';
import SpaceEventEditView from '@/components/spaces/space/events/event/SpaceEventEditView.vue';

const routes: RouteRecordRaw[] = [
  {
    path: '/',
    component: MainView,
    name: 'Main',
    redirect: { name: 'MainHome' },
    children: [
      {
        path: 'main/home',
        component: MainHomeView,
        name: 'MainHome',
      },
      {
        path: 'main/notes',
        component: MainNotesView,
        name: 'MainNotes',
      },
      {
        path: 'main/events',
        component: MainEventsView,
        name: 'MainEvents',
      },
      {
        path: 'main/works',
        component: MainWorksView,
        name: 'MainWorks',
      },
    ],
  },
  {
    path: '/about',
    component: AboutView,
    name: 'About',
  },
  {
    path: '/sign-up',
    component: SignUpView,
    name: 'SignUp',
  },
  {
    path: '/sign-in',
    component: SignInView,
    name: 'SignIn',
  },
  {
    path: '/account',
    component: AccountView,
    name: 'Account',
    redirect: { name: 'AccountPublic' },
    children: [
      {
        path: 'public',
        component: AccountPublicView,
        name: 'AccountPublic',
      },
      {
        path: 'private',
        component: AccountPrivateView,
        name: 'AccountPrivate',
      },
      {
        path: 'spaces',
        component: AccountSpacesView,
        name: 'AccountSpaces',
      },
      {
        path: 'relationships',
        component: AccountRelationshipsView,
        name: 'AccountRelationships',
      },
    ],
  },
  {
    path: '/users/:userId',
    component: UserView,
    name: 'User',
    redirect: { name: 'UserNotes' },
    children: [
      {
        path: 'about',
        component: UserAboutView,
        name: 'UserAbout',
      },
      {
        path: 'notes/create',
        component: UserNoteCreateView,
        name: 'UserNoteCreate',
        meta: { requiresAuthentication: true},
      },
      {
        path: 'notes/:noteId/edit',
        component: UserNoteEditView,
        name: 'UserNoteEdit',
      },
      {
        path: 'notes/:noteId',
        component: UserNoteView,
        name: 'UserNote',
      },
      {
        path: 'notes',
        component: UserNotesView,
        name: 'UserNotes',
      },
      {
        path: 'events/create',
        component: UserEventCreateView,
        name: 'UserEventCreate',
        meta: { requiresAuthentication: true},
      },
      {
        path: 'events/:eventId/edit',
        component: UserEventEditView,
        name: 'UserEventEdit',
      },
      {
        path: 'events/:eventId/occurrence/:occurrenceId',
        component: UserEventOccurrenceView,
        name: 'UserEventOccurrence',
      },
      {
        path: 'events/:eventId',
        component: UserEventView,
        name: 'UserEvent',
      },
      {
        path: 'events',
        component: UserEventsView,
        name: 'UserEvents',
      },
      {
        path: 'works',
        component: UserWorksView,
        name: 'UserWorks',
      },
      {
        path: 'works/create',
        component: UserWorkCreateView,
        name: 'UserWorkCreate',
        meta: { requiresAuthentication: true},
      },
      {
        path: 'works/:workId/edit',
        component: UserWorkEditView,
        name: 'UserWorkEdit',
      },
      {
        path: 'works/:workId',
        component: UserWorkView,
        name: 'UserWork',
      },
      {
        path: 'spaces',
        component: UserSpacesView,
        name: 'UserSpaces',
      },
      {
        path: 'spaces/create',
        component: UserSpaceCreateView,
        name: 'UserSpaceCreate',
        meta: { requiresAuthentication: true},
      },
    ],
  },
  {
    path: '/spaces/create',
    component: SpaceCreateView,
    name: 'SpaceCreate',
    meta: { requiresAuthentication: true},
  },
  {
    path: '/spaces/:spaceId',
    component: SpaceView,
    name: 'Space',
    redirect: { name: 'SpaceNotes' },
    children: [
      {
        path: 'about',
        component: SpaceAboutView,
        name: 'SpaceAbout',
      },
      {
        path: 'notes/create',
        component: SpaceNoteCreateView,
        name: 'SpaceNoteCreate',
        meta: { requiresAuthentication: true},
      },
      {
        path: 'notes/:noteId/edit',
        component: SpaceNoteEditView,
        name: 'SpaceNoteEdit',
      },
      {
        path: 'notes/:noteId',
        component: SpaceNoteView,
        name: 'SpaceNote',
      },
      {
        path: 'notes',
        component: SpaceNotesView,
        name: 'SpaceNotes',
      },
      {
        path: 'events/create',
        component: SpaceEventCreateView,
        name: 'SpaceEventCreate',
        meta: { requiresAuthentication: true},
      },
      {
        path: 'events/:eventId/edit',
        component: SpaceEventEditView,
        name: 'SpaceEventEdit',
      },
      {
        path: 'events/:eventId',
        component: SpaceEventView,
        name: 'SpaceEvent',
      },
      {
        path: 'events',
        component: SpaceEventsView,
        name: 'SpaceEvents',
      },
      {
        path: 'works',
        component: SpaceWorksView,
        name: 'SpaceWorks',
      },
      {
        path: 'works/create',
        component: SpaceWorkCreateView,
        name: 'SpaceWorkCreate',
        meta: { requiresAuthentication: true},
      },
      {
        path: 'works/:workId/edit',
        component: SpaceWorkEditView,
        name: 'SpaceWorkEdit',
      },
      {
        path: 'works/:workId',
        component: SpaceWorkView,
        name: 'SpaceWork',
      },
    ],
  },
  {
    path: '/spaces/:spaceId/edit',
    component: SpaceEditView,
    name: 'SpaceEdit',
    redirect: { name: 'SpaceEditNotes' },
    children: [
      {
        path: 'notes/create',
        component: SpaceEditNoteCreateView,
        name: 'SpaceEditNoteCreate',
        meta: { requiresAuthentication: true},
      },
      {
        path: 'notes/:noteId/edit',
        component: SpaceEditNoteEditView,
        name: 'SpaceEditNoteEdit',
      },
      {
        path: 'notes',
        component: SpaceEditNotesView,
        name: 'SpaceEditNotes',
      },
      {
        path: 'display',
        component: SpaceEditDisplayView,
        name: 'SpaceEditDisplay',
      },
    ],
  },
  {
    path: '/tags/:tagId',
    component: TagsView,
    name: 'Tags',
  },
  {
    path: '/users',
    component: UsersView,
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
  linkActiveClass: '',
  linkExactActiveClass: '',
})

router.beforeEach((to, from) => {
  // TODO figure out if authenticated
  const isAuthenticated = true;

  if (to.meta.requiresAuthentication && !isAuthenticated) {
    return {
      name: 'SignIn',
      query: { redirect: to.fullPath }
    }
  }
})

export default router
