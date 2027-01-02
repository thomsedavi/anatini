<script setup lang="ts">
  import { ref } from 'vue';
  import { useRouter } from 'vue-router';
  import { apiFetchAuthenticated } from '@/common/apiFetch';
  import { markdownArticleToHtmlArticle } from '@/common/markdownToHtml/markdownArticleToHtmlArticle';
  import { store } from '@/common/store';
  import { isOwner } from '@/common/storeUtils';
  import type { ContentStatus, InputError, Status, StatusActions, Visibility, Work } from '@/common/types';
  import { tidy } from '@/common/utils';
  import InputText from '@/components/ui/InputText.vue';
  import InputTextArea from '@/components/ui/InputTextArea.vue';
  import StatusSelect from '@/components/ui/StatusSelect.vue';
  import SubmitButton from '@/components/ui/SubmitButton.vue';
  import VisibilitySelect from '@/components/ui/VisibilitySelect.vue';

  const router = useRouter();

  const props = defineProps<{
    dataUserId: string,
    dataUserHandle: string,
    dataUserName: string,
    dataUserVisibility: Visibility,
    dataStatus: Status,
    dataInputErrors: InputError[],
  }>();

  const emit = defineEmits<{
    'update-status': [newStatus: Status],
    'update-errors': [newInputErrors: InputError[]],
  }>();

  const inputTitle = ref<string>('');
  const inputBody = ref<string>('');
  const inputVisibility = ref<Visibility>(props.dataUserVisibility);
  const inputStatus = ref<ContentStatus>('Published');
  const inputHandle = ref<string>('');
  const inputPublishedAtNz = ref<string>('');

  function getError(id: string): string | undefined {
    return props.dataInputErrors.find(inputError => inputError.id === id)?.message;
  }

  async function postWork() {
    emit('update-errors', []);

    const tidiedTitle = tidy(inputTitle.value);

    const inputErrors: InputError[] = [];

    if (tidiedTitle === '') {
      inputErrors.push({ id: 'title', message: 'Title is required' });
    }

    if (inputErrors.length > 0) {
      emit('update-errors', inputErrors);

      return;
    }

    emit('update-status', 'pending');

    const input = `users/${props.dataUserId}/works`;

    const statusActions: StatusActions = {
      201: (response?: Response) => {
          response?.json()
            .then((value: Work) => {
              router.push({ name: 'UserWork', params: { userId: props.dataUserHandle, workId: value.handle } });
            });
      },
      400: () => {
        emit('update-status', 'error');
      }
    }

    const body = new FormData();

    body.append('title', tidiedTitle);
    body.append('visibility', inputVisibility.value);
    body.append('status', inputStatus.value);

    if (tidy(inputHandle.value) !== '') {
      body.append('handle', tidy(inputHandle.value));
    }

    if (tidy(inputBody.value) !== '') {
      body.append('body', markdownArticleToHtmlArticle(inputBody.value));
    }

    if (inputPublishedAtNz.value !== '') {
      body.append('publishedAtNz', inputPublishedAtNz.value);
    }

    const init = { method: "POST", body: body };

    apiFetchAuthenticated({ input, statusActions, init });
  }
</script>

<template>
  <section id="panel-works" role="tabpanel" aria-labelledby="tab-works">
    <nav aria-label="Breadcrumb">
      <ol role="list">
        <li>
          <RouterLink :to="{ name: 'UserWorks', params: { userId: dataUserHandle } }"><span aria-hidden="true">&larr;</span> Back to all works by {{ dataUserName }}</RouterLink>
        </li>
      </ol>
    </nav>
    
    <header>
      <h2>Create Work</h2>
    </header>

    <article v-if="store.account.isTrusted !== true">
      <h3>Nope</h3>
      <p>To create works you must be trusted by at least two other users</p>
    </article>

    <article v-else-if="!isOwner('User', dataUserId)">
      <h3>Nope</h3>
      <p>You cannot create works for this user</p>
    </article>

    <form v-else @submit.prevent="postWork" :action="`/api/users/${dataUserId}/works`" method="POST" novalidate>
      <InputText
        v-model="inputTitle"
        label="Title"
        name="title"
        id="title"
        :maxlength="256"
        :required="true"
        help="The name of your work"
        :error="getError('title')" />

      <InputTextArea
        v-model="inputBody"
        type="Work"
        label="Description"
        name="body"
        id="body"
        :maxLength="512"
        :error="getError('body')" />

      <VisibilitySelect v-model="inputVisibility" :public-disabled="dataUserVisibility !== 'Public'" />

      <StatusSelect v-model="inputStatus" :archive-active="false" />

      <InputText
        v-model="inputHandle"
        label="Handle"
        name="handle"
        id="handle"
        :maxlength="64"
        help="lower case with hyphens (e.g. 'my-anatini-work'), optional custom web address"
        :error="getError('handle')" />

      <InputText
        v-model="inputPublishedAtNz"
        type="datetime-local"
        label="Date & Time (NZ)"
        name="publishedAtNz"
        id="publishedAtNz"
        help="Work publication date, if any. Works published in the future will not be visible until the scheduled time."
        :error="getError('publishedAtNz')" />

      <SubmitButton
        :busy="dataStatus === 'pending'"
        text="Create"
        busy-text="Creating..." />
    </form>
  </section>
</template>
