<script setup lang="ts">
  import { nextTick, ref } from 'vue';
  import { useRoute, useRouter } from 'vue-router';
  import { apiFetch } from '@/common/apiFetch';
  import { store } from '@/common/store';
  import type { Account, InputError, Status, StatusActions } from '@/common/types';
  import { tidy } from '@/common/utils';
  import InputCheckbox from '@/components/ui/InputCheckbox.vue';
  import InputText from '@/components/ui/InputText.vue';
  import SubmitButton from '@/components/ui/SubmitButton.vue';

  const router = useRouter();
  const route = useRoute();

  const inputEmail = ref<string>('');
  const inputPassword = ref<string>('');
  const inputIsPersistent = ref<boolean>(false);
  const inputErrors = ref<InputError[]>([]);
  const status = ref<Status>('idle');
  const errorSectionRef = ref<HTMLElement | null>(null);

  function getError(id: string): string | undefined {
    return inputErrors.value.find(inputError => inputError.id === id)?.message;
  }

  async function signIn(event: Event) {
    if ((event as SubmitEvent).submitter?.ariaDisabled === 'true')
    {
      return;
    }

    inputErrors.value = [];

    const tidiedEmail = tidy(inputEmail.value);

    if (tidiedEmail === '') {
      inputErrors.value.push({id: 'email', message: 'Email is required'});
    }

    if (inputPassword.value === '') {
      inputErrors.value.push({id: 'password', message: 'Password is required'});
    }

    if (inputErrors.value.length > 0) {
      nextTick(() => {
        errorSectionRef.value?.focus();
      });

      return;
    }

    status.value = 'pending';

    const input = 'authentication/sign-in';

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: Account) => {
            status.value = 'success';
            
            store.account = value;
            
            let path = '/';

            if (typeof route.query.redirect === 'string') {
              path = route.query.redirect;
            }

            router.replace({ path: path });
          })
          .catch(() => {
            status.value = 'error';
          });
      },
      401: () => {
        status.value = 'error';

        inputErrors.value.push({id: 'password', message: 'Unable to match email and password'});

        nextTick(() => {
          errorSectionRef.value?.focus();
        });
      },
      500: () => {
        status.value = 'error';

        inputErrors.value.push({id: 'password', message: 'There was an error logging you in, please try again'});

        nextTick(() => {
          errorSectionRef.value?.focus();
        });
      }
    }

    const body = new FormData();

    body.append('email', tidiedEmail);
    body.append('password', inputPassword.value);

    if (inputIsPersistent.value === true) {
      body.append('isPersistent', 'true');
    }

    const init = { method: "POST", body: body };

    apiFetch({ input, statusActions, init });
  }
</script>

<template>
  <main role="main" id="main" tabindex="-1">
    <header>
      <h1>Sign In</h1>
    </header>

    <section id="errors" v-if="inputErrors.length > 0" ref="errorSectionRef" tabindex="-1" aria-live="assertive" aria-labelledby="heading-errors">
      <h2 id="heading-errors">There was a problem Logging In</h2>
      <ul role="list">
        <li v-for="error in inputErrors" :key="'error' + error.id">
          <a :href="'#input-' + error.id">{{ error.message }}</a>
        </li>
      </ul>
    </section>

    <section>
      <form @submit.prevent="signIn" action="/api/authentication/sign-in" method="POST" novalidate :aria-busy="status === 'pending' ? true : undefined">
        <InputText
          type="email"
          v-model="inputEmail"
          label="Email"
          name="email"
          id="email"
          :error="getError('email')"
          autocomplete="email" />

        <InputText
          type="password"
          v-model="inputPassword"
          label="Password"
          name="password"
          id="password"
          :error="getError('password')"
          autocomplete="current-password" />

        <InputCheckbox
          v-model="inputIsPersistent"
          label="Remember Me"
          name="is-persistent"
          id="is-persistent"
          help="Remember you" />

        <SubmitButton
          :busy="status === 'pending'"
          text="Log In"
          busy-text="Logging In..." />
      </form>
    </section>

    <p role="status" class="visually-hidden" aria-live="polite">{{ status === 'pending' ? 'Busy...' : undefined }}</p>
  </main>
</template>
