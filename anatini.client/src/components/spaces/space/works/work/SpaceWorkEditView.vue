<script setup lang="ts">
  import { ref, watch } from 'vue';
  import { useRoute, useRouter } from 'vue-router';
  import { apiFetchAuthenticated } from '@/common/apiFetch';
  import { markdownArticleToHtmlArticle } from '@/common/markdownToHtml/markdownArticleToHtmlArticle';
  import type { APIResponse, InputError, Status, StatusActions, Work } from '@/common/types';
  import { parseFromBodyString, parseParams, tidy, type Params } from '@/common/utils';
  import InputTextArea from '@/components/ui/InputTextArea.vue';
  import SubmitButton from '@/components/ui/SubmitButton.vue';

  const route = useRoute();
  const router = useRouter();

  const props = defineProps<{
    dataSpaceHandle: string,
    dataSpaceName: string,
    dataStatus: Status,
    dataInputErrors: InputError[],
  }>();

  const emit = defineEmits<{
    'update-status': [newStatus: Status],
    'update-errors': [newInputErrors: InputError[]],
  }>();

  const workResponse = ref<APIResponse<Work>>({});
  const inputBody = ref<string>('');

  watch([() => route.params.spaceId, () => route.params.workId], (params: Params) => fetchWork(parseParams(params)), { immediate: true });

  async function fetchWork(params: string[]) {
    const input = `spaces/${params[0]}/works/${params[1]}`;

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: Work) => {
            workResponse.value = { data: value };
            inputBody.value = parseFromBodyString(value.body);
          });
      },
    }

    apiFetchAuthenticated({ input, statusActions });
  }

  function noChange(): boolean {
    if (workResponse.value.data === undefined) {
      return true;
    } else if (tidy(inputBody.value) !== '' && markdownArticleToHtmlArticle(inputBody.value) !== workResponse.value.data.body) {
      return false;
    }

    return true;
  }

  function getError(id: string): string | undefined {
    return props.dataInputErrors.find(inputError => inputError.id === id)?.message;
  }

  async function patchWork() {
    if (workResponse.value.data === undefined) {
      return;
    }

    emit('update-errors', []);

    if (noChange()) {
      emit('update-errors', [{ id: 'article', message: 'Work has not been modified' }]);

      return;
    }

    const input = `spaces/${route.params.spaceId}/works/${route.params.workId}`;

    const statusActions: StatusActions = {
      200: (response?: Response) => {
          response?.json()
            .then((value: Work) => {
              router.push({ name: 'SpaceWork', params: { spaceId: props.dataSpaceHandle, workId: value.handle } });
            });
      }
    }
    
    const body = new FormData();

    if (markdownArticleToHtmlArticle(inputBody.value) !== workResponse.value.data.body) {
      body.append('body', markdownArticleToHtmlArticle(inputBody.value));
    }

    const init = { method: "PATCH", body: body };

    apiFetchAuthenticated({ input, statusActions, init });
  }
</script>

<template>
  <section id="panel-works" role="tabpanel" aria-labelledby="tab-works">
    <nav aria-label="Breadcrumb">
      <ol role="list">
        <li>
          <RouterLink :to="{ name: 'SpaceWorks', params: { spaceId: dataSpaceHandle } }"><span aria-hidden="true">&larr;</span> Back to all works by {{ dataSpaceName }}</RouterLink>
        </li>
      </ol>
    </nav>

    <header>
      <h2>Edit Work</h2>
    </header>

    <template v-if="workResponse === null">
      <p role="status" class="visually-hidden" aria-live="polite">Please wait while the work information is fetched.</p>
                
      <progress max="100">Fetching work...</progress>
    </template>

    <template v-if="workResponse.error !== undefined">
      <p>
        {{ workResponse.error.body }}
      </p>
    </template>

    <template v-if="workResponse.data !== undefined">
      <form @submit.prevent="patchWork" :action="`/api/spaces/${route.params.spaceId}/works/${route.params.postId}`" method="POST" novalidate>
        <InputTextArea
          v-model="inputBody"
          type="Work"
          label="Description"
          name="body"
          id="body"
          :maxLength="512"
          :error="getError('body')" />

        <SubmitButton
          :busy="dataStatus === 'pending'"
          text="Update"
          busy-text="Updating..." />
      </form>
    </template>
  </section>
</template>
