<script setup lang="ts">
  import { ref, watch } from 'vue';
  import { useRoute } from 'vue-router';
  import { apiFetch } from '@/common/apiFetch';
  import type { APIResponse, Content, StatusActions, Work } from '@/common/types';
  import { parseParams, updateContent, type Params } from '@/common/utils';
  import ContentArticle from '@/components/ui/ContentArticle.vue';

  const route = useRoute();

  defineProps<{
    dataSpaceId: string,
    dataSpaceHandle: string,
    dataSpaceName: string,
  }>();

  const workResponse = ref<APIResponse<Work>>({});

  watch([() => route.params.spaceId, () => route.params.workId], (params: Params) => fetchWork(parseParams(params)), { immediate: true });

  async function fetchWork(params: string[]) {
    const input = `spaces/${params[0]}/works/${params[1]}`;

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: Work) => {
            workResponse.value = { data: value };
          })
          .catch(() => {
            workResponse.value = { error: { status: 'unknown', heading: 'Unknown Error', body: 'There was a problem fetching this work' }};
          });
      },
      401: () => {
        workResponse.value = { error: { status: '401', heading: '401 Unauthorised', body: 'You do not have access to this work' }};
      },
      403: () => {
        workResponse.value = { error: { status: '403', heading: '403 Forbidden', body: 'You do not have access to this work' }};
      },
      404: () => {
        workResponse.value = { error: { status: '404', heading: '404 Not Found', body: 'Work not found' }};
      },
      500: () => {
        workResponse.value = { error: { status: '500', heading: '500 Internal Server Error', body: 'There was a problem fetching this work' }};
      }
    }

    apiFetch({ input, statusActions });
  }
</script>

<template>
  <section id="panel-works" role="tabpanel" aria-labelledby="tab-works" tabindex="0">
    <nav aria-label="Breadcrumb">
      <ol role="list">
        <li>
          <RouterLink :to="{ name: 'SpaceWorks', params: { spaceId: dataSpaceHandle } }"><span aria-hidden="true">&larr;</span> Back to all works by {{ dataSpaceName }}</RouterLink>
        </li>
      </ol>
    </nav>

    <ContentArticle v-if="workResponse.data !== undefined" :content="workResponse.data" content-type="Work" :is-main="true" @update-content="(newWork: Content) => updateContent(workResponse.data!, newWork)" />

    <article v-if="workResponse.error !== undefined" :data-status="workResponse.error.status">
      <h2>{{ workResponse.error.heading }}</h2>
      <p>{{ workResponse.error.body }}</p>
    </article>
  </section>
</template>
